using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace LetheChat
{
    public sealed class GpuDetectionResult
    {
        public List<string> AdapterNames { get; } = [];
        public bool HasNvidia { get; set; }
        public bool HasAmd { get; set; }
        public bool HasIntel { get; set; }

        public string PrimaryGpuName =>
            AdapterNames.FirstOrDefault(n => n.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
            ?? AdapterNames.FirstOrDefault(n => n.Contains("AMD", StringComparison.OrdinalIgnoreCase) || n.Contains("Radeon", StringComparison.OrdinalIgnoreCase))
            ?? AdapterNames.FirstOrDefault(n => n.Contains("Intel", StringComparison.OrdinalIgnoreCase))
            ?? AdapterNames.FirstOrDefault()
            ?? "No dedicated GPU detected";
    }

    public sealed class LlamaReleaseAsset
    {
        public string Name { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
    }

    public sealed class LlamaBuildOption
    {
        public string VariantKey { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsRecommended { get; set; }
        public int SortOrder { get; set; }
        public LlamaReleaseAsset PrimaryAsset { get; set; } = null!;
        public LlamaReleaseAsset? CompanionAsset { get; set; }

        public long TotalSizeBytes => PrimaryAsset.SizeBytes + (CompanionAsset?.SizeBytes ?? 0);

        public string FormattedSize => FormatBytes(TotalSizeBytes);

        public override string ToString()
        {
            var rec = IsRecommended ? " [Recommended]" : string.Empty;
            var extra = CompanionAsset != null ? " + CUDA DLLs" : string.Empty;
            return $"{DisplayName}{rec} ({FormattedSize}{extra})";
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes <= 0) return "Unknown size";
            double mb = bytes / (1024.0 * 1024.0);
            if (mb >= 1024.0)
                return $"{mb / 1024.0:F2} GB";
            return $"{mb:F0} MB";
        }
    }

    public sealed class LlamaReleaseInfo
    {
        public string DisplayVersion { get; set; } = string.Empty;
        public string BuildTag { get; set; } = string.Empty;
        public string ReleasePageUrl { get; set; } = LlamaCppDownloader.ReleasesPageUrl;
        public List<LlamaBuildOption> Builds { get; } = [];
    }

    public sealed class LlamaDownloadProgress
    {
        public string Stage { get; set; } = string.Empty;
        public int Percent { get; set; }
        public long BytesDownloaded { get; set; }
        public long TotalBytes { get; set; }
        public double SpeedBytesPerSecond { get; set; }
    }

    /// <summary>
    /// Discovers, downloads, and extracts official Windows llama.cpp releases from GitHub.
    /// </summary>
    public static class LlamaCppDownloader
    {
        public const string ReleasesPageUrl = "https://github.com/ggml-org/llama.cpp/releases";
        private const string LatestReleaseApiUrl = "https://api.github.com/repos/ggml-org/llama.cpp/releases/latest";
        private const string ReleasesListApiUrl = "https://api.github.com/repos/ggml-org/llama.cpp/releases?per_page=10";
        private const string ReleaseByTagApiFormat = "https://api.github.com/repos/ggml-org/llama.cpp/releases/tags/{0}";

        private static readonly HttpClient Http = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(30)
            };
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("LetheChat", "1.0"));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            return client;
        }

        public static string DefaultInstallDirectory =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "llama.cpp");

        /// <summary>
        /// Converts a path inside the application directory into a portable relative path;
        /// returns the full path otherwise.
        /// </summary>
        public static string ToPortablePathIfLocal(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return string.Empty;

            var absTarget = Path.GetFullPath(fullPath);
            var appRoot = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

            if (absTarget.StartsWith(appRoot, StringComparison.OrdinalIgnoreCase))
                return Path.GetRelativePath(appRoot, absTarget);

            return absTarget;
        }

        #region GPU Detection (Windows)

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DISPLAY_DEVICE
        {
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;
            public int StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceID;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceKey;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool EnumDisplayDevices(string? lpDevice, uint iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, uint dwFlags);

        public static GpuDetectionResult DetectGpus()
        {
            var result = new GpuDetectionResult();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                uint idx = 0;
                while (idx < 32)
                {
                    var dev = new DISPLAY_DEVICE { cb = Marshal.SizeOf<DISPLAY_DEVICE>() };
                    if (!EnumDisplayDevices(null, idx++, ref dev, 0))
                        break;

                    var name = dev.DeviceString?.Trim();
                    if (string.IsNullOrWhiteSpace(name))
                        continue;
                    if (name.Contains("Microsoft Basic", StringComparison.OrdinalIgnoreCase) ||
                        name.Contains("Remote Display", StringComparison.OrdinalIgnoreCase) ||
                        name.Contains("Virtual", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (seen.Add(name))
                    {
                        result.AdapterNames.Add(name);
                        if (name.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
                            result.HasNvidia = true;
                        else if (name.Contains("AMD", StringComparison.OrdinalIgnoreCase) ||
                                 name.Contains("Radeon", StringComparison.OrdinalIgnoreCase))
                            result.HasAmd = true;
                        else if (name.Contains("Intel", StringComparison.OrdinalIgnoreCase))
                            result.HasIntel = true;
                    }
                }
            }
            catch
            {
                // Non-critical hint; fall back gracefully.
            }

            return result;
        }

        #endregion

        /// <summary>
        /// Queries GitHub for the latest official Windows llama.cpp build and classifies available GPU/CPU packages.
        /// </summary>
        public static async Task<LlamaReleaseInfo> FetchLatestReleaseAsync(GpuDetectionResult? gpuInfo = null, CancellationToken ct = default)
        {
            gpuInfo ??= DetectGpus();
            string arch = RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "arm64" : "x64";

            // Use a short timeout for GitHub API metadata checks so offline / black-holed networks fail fast
            // instead of hanging on the 30-minute download HttpClient timeout.
            using var metadataTimeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct, metadataTimeoutCts.Token);
            var apiCt = linkedCts.Token;

            JObject? binaryRelease = null;
            string? stableVersionLabel = null;

            try
            {
                // 1. Check /releases/latest first.
                var latest = await FetchJsonObjectAsync(LatestReleaseApiUrl, apiCt).ConfigureAwait(false);
                if (latest != null)
                {
                    var latestAssets = ExtractAssets(latest);
                    if (HasWindowsBinaryZips(latestAssets, arch))
                    {
                        binaryRelease = latest;
                    }
                    else
                    {
                        // ggml-org/llama.cpp stable releases (e.g. v1.2.0) publish a nightly-tag.txt asset
                        // pointing to the matching bXXXXX release that hosts the Windows binary zips.
                        var nightlyAsset = latestAssets.FirstOrDefault(a =>
                            a.Name.Equals("nightly-tag.txt", StringComparison.OrdinalIgnoreCase));
                        if (nightlyAsset != null && !string.IsNullOrWhiteSpace(nightlyAsset.DownloadUrl))
                        {
                            var tagText = (await Http.GetStringAsync(nightlyAsset.DownloadUrl, apiCt).ConfigureAwait(false)).Trim();
                            if (!string.IsNullOrWhiteSpace(tagText))
                            {
                                stableVersionLabel = latest["tag_name"]?.ToString();
                                var resolved = await FetchJsonObjectAsync(string.Format(ReleaseByTagApiFormat, Uri.EscapeDataString(tagText)), apiCt).ConfigureAwait(false);
                                if (resolved != null && HasWindowsBinaryZips(ExtractAssets(resolved), arch))
                                    binaryRelease = resolved;
                            }
                        }
                    }
                }

                // 2. Fallback: scan recent releases for the newest one with Windows binary zips.
                if (binaryRelease == null)
                {
                    var releasesArray = await FetchJsonArrayAsync(ReleasesListApiUrl, apiCt).ConfigureAwait(false);
                    if (releasesArray != null)
                    {
                        foreach (var token in releasesArray.OfType<JObject>())
                        {
                            if (token["draft"]?.Value<bool>() == true)
                                continue;
                            if (HasWindowsBinaryZips(ExtractAssets(token), arch))
                            {
                                binaryRelease = token;
                                break;
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                throw new InvalidOperationException("Timed out while contacting GitHub. Check your internet connection or use a local llama-server.exe.");
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException("No internet connection or GitHub is currently unreachable.");
            }

            if (binaryRelease == null)
                throw new InvalidOperationException("Could not find any Windows llama.cpp release packages on GitHub.");

            var buildTag = binaryRelease["tag_name"]?.ToString() ?? "latest";
            var info = new LlamaReleaseInfo
            {
                BuildTag = buildTag,
                DisplayVersion = string.IsNullOrWhiteSpace(stableVersionLabel)
                    ? buildTag
                    : $"{stableVersionLabel} ({buildTag})",
                ReleasePageUrl = binaryRelease["html_url"]?.ToString() ?? ReleasesPageUrl
            };

            var assets = ExtractAssets(binaryRelease);
            PopulateWindowsBuilds(info, assets, arch, gpuInfo);
            return info;
        }

        private static async Task<JObject?> FetchJsonObjectAsync(string url, CancellationToken ct)
        {
            using var resp = await Http.GetAsync(url, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
            {
                if ((int)resp.StatusCode == 403 || (int)resp.StatusCode == 429)
                    throw new InvalidOperationException("GitHub API rate limit reached. Please try again later or download manually from the Releases link.");
                return null;
            }
            var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            return JObject.Parse(body);
        }

        private static async Task<JArray?> FetchJsonArrayAsync(string url, CancellationToken ct)
        {
            using var resp = await Http.GetAsync(url, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
            {
                if ((int)resp.StatusCode == 403 || (int)resp.StatusCode == 429)
                    throw new InvalidOperationException("GitHub API rate limit reached. Please try again later or download manually from the Releases link.");
                return null;
            }
            var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            return JArray.Parse(body);
        }

        private static List<LlamaReleaseAsset> ExtractAssets(JObject release)
        {
            var result = new List<LlamaReleaseAsset>();
            if (release["assets"] is not JArray arr)
                return result;

            foreach (var item in arr.OfType<JObject>())
            {
                var name = item["name"]?.ToString();
                var url = item["browser_download_url"]?.ToString();
                var size = item["size"]?.Value<long>() ?? 0;
                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(url))
                {
                    result.Add(new LlamaReleaseAsset
                    {
                        Name = name,
                        DownloadUrl = url,
                        SizeBytes = size
                    });
                }
            }
            return result;
        }

        private static bool HasWindowsBinaryZips(List<LlamaReleaseAsset> assets, string arch)
        {
            var suffix = $"-{arch}.zip";
            return assets.Any(a =>
                a.Name.StartsWith("llama-", StringComparison.OrdinalIgnoreCase) &&
                a.Name.Contains("-bin-win-", StringComparison.OrdinalIgnoreCase) &&
                a.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
        }

        private static void PopulateWindowsBuilds(LlamaReleaseInfo info, List<LlamaReleaseAsset> assets, string arch, GpuDetectionResult gpu)
        {
            var suffix = $"-{arch}.zip";
            var winBinaries = assets.Where(a =>
                a.Name.StartsWith("llama-", StringComparison.OrdinalIgnoreCase) &&
                a.Name.Contains("-bin-win-", StringComparison.OrdinalIgnoreCase) &&
                a.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)).ToList();

            var cudartAssets = assets.Where(a =>
                a.Name.StartsWith("cudart-", StringComparison.OrdinalIgnoreCase) &&
                a.Name.Contains("-win-", StringComparison.OrdinalIgnoreCase) &&
                a.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)).ToList();

            var rxVariant = new Regex(@"-bin-win-(.+)-" + Regex.Escape(arch) + @"\.zip$", RegexOptions.IgnoreCase);

            foreach (var asset in winBinaries)
            {
                var match = rxVariant.Match(asset.Name);
                if (!match.Success)
                    continue;

                var variant = match.Groups[1].Value;
                LlamaReleaseAsset? companion = null;

                if (variant.StartsWith("cuda-", StringComparison.OrdinalIgnoreCase))
                {
                    companion = cudartAssets.FirstOrDefault(c =>
                        c.Name.Contains($"-win-{variant}-{arch}.zip", StringComparison.OrdinalIgnoreCase));
                }

                var (displayName, description, sortOrder) = DescribeVariant(variant, arch);
                info.Builds.Add(new LlamaBuildOption
                {
                    VariantKey = variant,
                    DisplayName = displayName,
                    Description = description,
                    SortOrder = sortOrder,
                    PrimaryAsset = asset,
                    CompanionAsset = companion
                });
            }

            // Pick a single recommended build tailored to the detected GPU.
            LlamaBuildOption? recommended = null;
            if (gpu.HasNvidia)
            {
                // Prefer CUDA 12.x first for broadest NVIDIA driver compatibility, then any CUDA, then Vulkan.
                recommended = info.Builds.FirstOrDefault(b => b.VariantKey.StartsWith("cuda-12", StringComparison.OrdinalIgnoreCase))
                    ?? info.Builds.FirstOrDefault(b => b.VariantKey.StartsWith("cuda-", StringComparison.OrdinalIgnoreCase))
                    ?? info.Builds.FirstOrDefault(b => b.VariantKey.Equals("vulkan", StringComparison.OrdinalIgnoreCase));
            }
            else if (gpu.HasAmd || gpu.HasIntel)
            {
                recommended = info.Builds.FirstOrDefault(b => b.VariantKey.Equals("vulkan", StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                recommended = info.Builds.FirstOrDefault(b => b.VariantKey.Equals("vulkan", StringComparison.OrdinalIgnoreCase))
                    ?? info.Builds.FirstOrDefault(b => b.VariantKey.Equals("cpu", StringComparison.OrdinalIgnoreCase));
            }

            if (recommended != null)
            {
                recommended.IsRecommended = true;
                recommended.SortOrder = -1;
            }

            info.Builds.Sort((a, b) =>
            {
                int cmp = a.SortOrder.CompareTo(b.SortOrder);
                return cmp != 0 ? cmp : string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
            });
        }

        private static (string DisplayName, string Description, int SortOrder) DescribeVariant(string variant, string arch)
        {
            var lower = variant.ToLowerInvariant();
            if (lower == "vulkan")
            {
                return (
                    $"Vulkan GPU ({arch})",
                    "Works on NVIDIA, AMD, and Intel GPUs. Small download, no extra drivers or toolkits required.",
                    10
                );
            }
            if (lower.StartsWith("cuda-"))
            {
                var ver = variant["cuda-".Length..];
                bool is12 = ver.StartsWith("12.", StringComparison.OrdinalIgnoreCase);
                return (
                    $"NVIDIA CUDA {ver} ({arch})",
                    is12
                        ? "Fastest option for NVIDIA GPUs with broad driver compatibility. Downloads both llama.cpp and CUDA runtime DLLs."
                        : "For NVIDIA GPUs with the latest drivers supporting CUDA " + ver + ". Downloads both llama.cpp and CUDA runtime DLLs.",
                    is12 ? 20 : 25
                );
            }
            if (lower.StartsWith("rocm"))
            {
                var ver = variant.Length > 5 ? variant[5..] : string.Empty;
                var label = string.IsNullOrEmpty(ver) ? $"AMD ROCm ({arch})" : $"AMD ROCm {ver} ({arch})";
                return (
                    label,
                    "Native AMD HIP/ROCm backend for supported Radeon GPUs. Use Vulkan if your GPU is not listed for ROCm.",
                    30
                );
            }
            if (lower.StartsWith("sycl"))
            {
                return (
                    $"Intel SYCL ({arch})",
                    "Intel Arc and integrated GPU backend using oneAPI/SYCL.",
                    40
                );
            }
            if (lower.StartsWith("openvino"))
            {
                return (
                    $"Intel OpenVINO ({arch})",
                    "Intel CPU/GPU/NPU backend using OpenVINO.",
                    45
                );
            }
            if (lower.StartsWith("opencl"))
            {
                return (
                    $"OpenCL ({variant}, {arch})",
                    "OpenCL GPU acceleration (primarily for Windows on ARM / Adreno devices).",
                    50
                );
            }
            if (lower == "cpu")
            {
                return (
                    $"CPU Only ({arch})",
                    "Runs entirely on your processor. Slowest option, but works on any PC without a dedicated GPU.",
                    90
                );
            }
            return ($"{variant} ({arch})", "Windows llama.cpp binary package.", 60);
        }

        /// <summary>
        /// Downloads the selected build (and companion CUDA DLL archive if applicable),
        /// extracts into <paramref name="destinationDir"/>, and returns the full path to llama-server.exe.
        /// </summary>
        public static async Task<string> DownloadAndInstallAsync(
            LlamaBuildOption build,
            string destinationDir,
            IProgress<LlamaDownloadProgress>? progress = null,
            CancellationToken ct = default)
        {
            if (build is null) throw new ArgumentNullException(nameof(build));
            if (string.IsNullOrWhiteSpace(destinationDir)) throw new ArgumentException("Destination directory cannot be empty.", nameof(destinationDir));

            // Stop any running managed server so binaries aren't locked during overwrite.
            if (Program.LlamaCppProcess.IsRunning)
            {
                progress?.Report(new LlamaDownloadProgress { Stage = "Stopping running llama-server...", Percent = 0 });
                await Program.LlamaCppProcess.KillAsync().ConfigureAwait(false);
            }

            var fullDestDir = Path.GetFullPath(destinationDir);
            Directory.CreateDirectory(fullDestDir);

            var assetsToDownload = new List<LlamaReleaseAsset> { build.PrimaryAsset };
            if (build.CompanionAsset != null)
                assetsToDownload.Add(build.CompanionAsset);

            long grandTotalBytes = assetsToDownload.Sum(a => a.SizeBytes);
            long grandDownloaded = 0;
            var tempFiles = new List<string>();

            try
            {
                // Phase 1: Download archives (0% - 88% of bar)
                for (int i = 0; i < assetsToDownload.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    var asset = assetsToDownload[i];
                    var tempPath = Path.Combine(fullDestDir, $".download-{Guid.NewGuid():N}.zip");
                    tempFiles.Add(tempPath);

                    string partLabel = assetsToDownload.Count > 1
                        ? $"Downloading ({i + 1}/{assetsToDownload.Count}): {asset.Name}"
                        : $"Downloading {asset.Name}...";

                    await DownloadFileAsync(asset.DownloadUrl, tempPath, (delta, speed) =>
                    {
                        grandDownloaded += delta;
                        int pct = grandTotalBytes > 0
                            ? (int)Math.Clamp((grandDownloaded * 88L) / grandTotalBytes, 0, 88)
                            : 0;
                        progress?.Report(new LlamaDownloadProgress
                        {
                            Stage = partLabel,
                            Percent = pct,
                            BytesDownloaded = grandDownloaded,
                            TotalBytes = grandTotalBytes,
                            SpeedBytesPerSecond = speed
                        });
                    }, ct).ConfigureAwait(false);
                }

                // Phase 2: Extract archives (88% - 100%)
                for (int i = 0; i < tempFiles.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    string extractLabel = tempFiles.Count > 1
                        ? $"Extracting files ({i + 1}/{tempFiles.Count})..."
                        : "Extracting files...";
                    int basePct = 88 + (i * 10 / tempFiles.Count);
                    progress?.Report(new LlamaDownloadProgress
                    {
                        Stage = extractLabel,
                        Percent = basePct,
                        BytesDownloaded = grandDownloaded,
                        TotalBytes = grandTotalBytes
                    });

                    await Task.Run(() => ExtractZipSafely(tempFiles[i], fullDestDir, ct), ct).ConfigureAwait(false);
                }

                // Locate llama-server.exe inside destinationDir
                var exePath = Directory.GetFiles(fullDestDir, "llama-server.exe", SearchOption.AllDirectories)
                    .OrderBy(p => p.Length)
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
                    throw new FileNotFoundException("Download finished, but llama-server.exe was not found inside the extracted archive.");

                progress?.Report(new LlamaDownloadProgress
                {
                    Stage = "Installation complete.",
                    Percent = 100,
                    BytesDownloaded = grandTotalBytes,
                    TotalBytes = grandTotalBytes
                });

                return exePath;
            }
            finally
            {
                foreach (var tmp in tempFiles)
                {
                    try
                    {
                        if (File.Exists(tmp))
                            File.Delete(tmp);
                    }
                    catch
                    {
                        // Ignore temp file cleanup errors.
                    }
                }
            }
        }

        private static async Task DownloadFileAsync(string url, string destinationPath, Action<long, double> onProgress, CancellationToken ct)
        {
            using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            await using var contentStream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            await using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

            var buffer = new byte[81920];
            var sw = Stopwatch.StartNew();
            long bytesSinceReport = 0;
            long totalFileBytes = 0;
            long lastReportMs = 0;

            int read;
            while ((read = await contentStream.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
                bytesSinceReport += read;
                totalFileBytes += read;

                long elapsedMs = sw.ElapsedMilliseconds;
                if (elapsedMs - lastReportMs >= 100)
                {
                    double speed = elapsedMs > 0 ? (totalFileBytes / (elapsedMs / 1000.0)) : 0;
                    onProgress(bytesSinceReport, speed);
                    bytesSinceReport = 0;
                    lastReportMs = elapsedMs;
                }
            }

            if (bytesSinceReport > 0)
            {
                double elapsedSec = Math.Max(0.001, sw.Elapsed.TotalSeconds);
                onProgress(bytesSinceReport, totalFileBytes / elapsedSec);
            }
        }

        private static void ExtractZipSafely(string zipPath, string destinationDir, CancellationToken ct)
        {
            var destRoot = Path.GetFullPath(destinationDir);
            if (!destRoot.EndsWith(Path.DirectorySeparatorChar))
                destRoot += Path.DirectorySeparatorChar;

            using var archive = ZipFile.OpenRead(zipPath);

            // Detect if every entry sits under a single common top-level folder so we can flatten it cleanly.
            string? singlePrefix = DetectSingleTopLevelFolder(archive);

            foreach (var entry in archive.Entries)
            {
                ct.ThrowIfCancellationRequested();

                var relativePath = entry.FullName.Replace('/', Path.DirectorySeparatorChar);
                if (singlePrefix != null && relativePath.StartsWith(singlePrefix, StringComparison.OrdinalIgnoreCase))
                    relativePath = relativePath[singlePrefix.Length..];

                if (string.IsNullOrEmpty(relativePath))
                    continue;

                var targetPath = Path.GetFullPath(Path.Combine(destRoot, relativePath));
                if (!targetPath.StartsWith(destRoot, StringComparison.OrdinalIgnoreCase))
                    continue; // Guard against zip-slip

                if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
                {
                    Directory.CreateDirectory(targetPath);
                    continue;
                }

                var parentDir = Path.GetDirectoryName(targetPath);
                if (!string.IsNullOrEmpty(parentDir))
                    Directory.CreateDirectory(parentDir);

                entry.ExtractToFile(targetPath, overwrite: true);
            }
        }

        private static string? DetectSingleTopLevelFolder(ZipArchive archive)
        {
            string? commonTop = null;
            bool hasFiles = false;

            foreach (var entry in archive.Entries)
            {
                var normalized = entry.FullName.Replace('\\', '/').TrimStart('/');
                if (string.IsNullOrEmpty(normalized))
                    continue;

                int slash = normalized.IndexOf('/');
                if (slash <= 0)
                    return null; // File at root level -> already flat

                hasFiles = true;
                var top = normalized[..slash];
                if (commonTop == null)
                    commonTop = top;
                else if (!commonTop.Equals(top, StringComparison.OrdinalIgnoreCase))
                    return null;
            }

            return hasFiles && commonTop != null ? commonTop + Path.DirectorySeparatorChar : null;
        }
    }
}
