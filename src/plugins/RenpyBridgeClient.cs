using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using LetheAISharp.LLM;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LetheChat.Plugins
{
    internal sealed class RenpyDiscoveryInfo
    {
        [JsonProperty("bridge_version")]
        public int BridgeVersion { get; set; }

        [JsonProperty("port")]
        public int Port { get; set; }

        [JsonProperty("pid")]
        public int Pid { get; set; }

        [JsonProperty("session_id")]
        public string SessionId { get; set; } = string.Empty;

        [JsonProperty("game_name")]
        public string GameName { get; set; } = string.Empty;

        [JsonProperty("game_version")]
        public string GameVersion { get; set; } = string.Empty;

        [JsonProperty("renpy_version")]
        public string RenpyVersion { get; set; } = string.Empty;
    }

    internal sealed class RenpyDialogueLine
    {
        [JsonProperty("seq")]
        public int Seq { get; set; }

        [JsonProperty("speaker")]
        public string Speaker { get; set; } = string.Empty;

        [JsonProperty("text")]
        public string Text { get; set; } = string.Empty;
    }

    internal sealed class RenpyChoiceItem
    {
        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("raw_index")]
        public int RawIndex { get; set; }

        [JsonProperty("caption")]
        public string Caption { get; set; } = string.Empty;

        [JsonProperty("chosen")]
        public bool Chosen { get; set; }
    }

    internal sealed class RenpyGameState
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("error")]
        public string? Error { get; set; }

        [JsonProperty("bridge_version")]
        public int BridgeVersion { get; set; }

        [JsonProperty("session_id")]
        public string SessionId { get; set; } = string.Empty;

        [JsonProperty("game_name")]
        public string GameName { get; set; } = string.Empty;

        [JsonProperty("game_version")]
        public string GameVersion { get; set; } = string.Empty;

        [JsonProperty("renpy_version")]
        public string RenpyVersion { get; set; } = string.Empty;

        [JsonProperty("mode")]
        public string Mode { get; set; } = "other";

        [JsonProperty("latest_seq")]
        public int LatestSeq { get; set; }

        [JsonProperty("timeline_changed")]
        public bool TimelineChanged { get; set; }

        [JsonProperty("new_dialogue")]
        public List<RenpyDialogueLine> NewDialogue { get; set; } = [];

        [JsonProperty("current_dialogue")]
        public RenpyDialogueLine? CurrentDialogue { get; set; }

        [JsonProperty("menu_id")]
        public string? MenuId { get; set; }

        [JsonProperty("selectable_choices")]
        public List<RenpyChoiceItem> SelectableChoices { get; set; } = [];

        [JsonProperty("disabled_choices")]
        public List<RenpyChoiceItem> DisabledChoices { get; set; } = [];

        [JsonProperty("visible_screens")]
        public List<string> VisibleScreens { get; set; } = [];

        [JsonProperty("input_prompt")]
        public string? InputPrompt { get; set; }

        [JsonProperty("confirm_message")]
        public string? ConfirmMessage { get; set; }

        [JsonProperty("recent_history")]
        public List<RenpyDialogueLine>? RecentHistory { get; set; }
    }

    internal sealed class RenpyHistoryResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("error")]
        public string? Error { get; set; }

        [JsonProperty("game_name")]
        public string GameName { get; set; } = string.Empty;

        [JsonProperty("entries")]
        public List<RenpyDialogueLine> Entries { get; set; } = [];
    }

    internal sealed class RenpySelectResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("selected")]
        public bool Selected { get; set; }

        [JsonProperty("stale")]
        public bool Stale { get; set; }

        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("caption")]
        public string Caption { get; set; } = string.Empty;

        [JsonProperty("menu_id")]
        public string? MenuId { get; set; }

        [JsonProperty("error")]
        public string? Error { get; set; }
    }

    internal sealed class RenpyAdvanceResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("advanced")]
        public bool Advanced { get; set; }

        [JsonProperty("mode")]
        public string Mode { get; set; } = string.Empty;

        [JsonProperty("seq")]
        public int Seq { get; set; }

        [JsonProperty("error")]
        public string? Error { get; set; }
    }

    /// <summary>
    /// Handles discovery, HTTP communication, delta tracking, screenshot temp caching,
    /// and mod script installation for the LetheChat Ren'Py bridge (<c>mods/renpy_bridge.rpy</c>).
    /// </summary>
    internal sealed class RenpyBridgeClient
    {
        public const int DefaultBridgePort = 17823;
        public const string InstalledBridgeFilename = "lethe_renpy_bridge.rpy";
        public const string DiscoveryFilename = "lethe_renpy_bridge.json";
        public const string BridgeConfigFilename = "lethe_renpy_bridge_config.json";
        private const int MaxCachedScreenshots = 50;

        private static readonly HttpClient Http = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.Zero,
                PooledConnectionIdleTimeout = TimeSpan.FromSeconds(1),
                UseProxy = false
            };
            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(8)
            };
            client.DefaultRequestHeaders.ConnectionClose = true;
            return client;
        }

        private static readonly string ScreenshotDir = Path.Combine(Path.GetTempPath(), "LetheChat_Renpy");

        private readonly object _stateLock = new();
        private string? _cachedBaseUrl;
        private string? _cachedGameFolder;
        private int _cachedPort;
        private string? _sessionId;
        private int _lastSeenSeq;
        private string? _lastMenuId;
        private List<RenpyChoiceItem> _lastSelectableChoices = [];

        /// <summary>
        /// Normalizes a user-supplied Ren'Py game folder. If the user picked the nested <c>game</c>
        /// subfolder directly, this resolves back to the game root directory.
        /// </summary>
        public static string NormalizeGameFolder(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            var trimmed = path.Trim().TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.IsNullOrEmpty(trimmed))
                return string.Empty;

            try
            {
                var full = Path.GetFullPath(trimmed);
                if (string.Equals(Path.GetFileName(full), "game", StringComparison.OrdinalIgnoreCase)
                    && !Directory.Exists(Path.Combine(full, "game")))
                {
                    var parent = Directory.GetParent(full);
                    if (parent is not null && Directory.Exists(parent.FullName))
                        return parent.FullName;
                }
                return full;
            }
            catch
            {
                return trimmed;
            }
        }

        /// <summary>
        /// Checks that a non-empty path points to a Ren'Py game root (i.e. contains a <c>game</c> subfolder).
        /// </summary>
        public static bool ValidateGameFolder(string? folder, out string normalized, out string error)
        {
            normalized = NormalizeGameFolder(folder);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                error = string.Empty;
                return true;
            }
            if (!Directory.Exists(normalized))
            {
                error = $"The folder '{normalized}' does not exist.";
                return false;
            }
            var gameSubdir = Path.Combine(normalized, "game");
            if (!Directory.Exists(gameSubdir))
            {
                error = $"'{normalized}' does not appear to be a Ren'Py game folder (no 'game' subfolder found).";
                return false;
            }
            error = string.Empty;
            return true;
        }

        /// <summary>
        /// Path to the bundled <c>mods/renpy_bridge.rpy</c> shipped alongside LetheChat.
        /// </summary>
        public static string GetSourceBridgePath() =>
            Path.Combine(AppContext.BaseDirectory, "mods", "renpy_bridge.rpy");

        /// <summary>
        /// Target path for the installed bridge script inside a Ren'Py game's <c>game/</c> folder.
        /// </summary>
        public static string GetInstalledBridgePath(string gameFolder) =>
            Path.Combine(NormalizeGameFolder(gameFolder), "game", InstalledBridgeFilename);

        /// <summary>
        /// Installs or updates <c>lethe_renpy_bridge.rpy</c> inside <paramref name="gameFolder"/>/game/,
        /// and syncs the optional port config file if a non-default port is configured.
        /// </summary>
        public static bool TryInstallBridge(string gameFolder, int bridgePort, out string message)
        {
            if (!ValidateGameFolder(gameFolder, out var normalized, out var validationError))
            {
                message = validationError;
                return false;
            }
            if (string.IsNullOrWhiteSpace(normalized))
            {
                message = "No game folder configured.";
                return false;
            }

            var sourcePath = GetSourceBridgePath();
            if (!File.Exists(sourcePath))
            {
                message = $"Bundled Ren'Py bridge script was not found at '{sourcePath}'.";
                return false;
            }

            var targetPath = GetInstalledBridgePath(normalized);
            try
            {
                var sourceBytes = File.ReadAllBytes(sourcePath);
                var needsCopy = !File.Exists(targetPath) || !File.ReadAllBytes(targetPath).SequenceEqual(sourceBytes);
                if (needsCopy)
                    File.WriteAllBytes(targetPath, sourceBytes);

                var cfgPath = Path.Combine(normalized, BridgeConfigFilename);
                if (bridgePort != DefaultBridgePort)
                {
                    var cfg = new JObject { ["port"] = bridgePort };
                    File.WriteAllText(cfgPath, cfg.ToString(Formatting.Indented), Encoding.UTF8);
                }
                else if (File.Exists(cfgPath))
                {
                    File.Delete(cfgPath);
                }

                message = needsCopy
                    ? $"Installed/updated '{InstalledBridgeFilename}' in '{Path.GetDirectoryName(targetPath)}'."
                    : $"Bridge script in '{Path.GetDirectoryName(targetPath)}' is already up to date.";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Failed to install Ren'Py bridge script into '{targetPath}': {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Resolves the live localhost base URL of a running Ren'Py bridge instance,
        /// reusing a cached endpoint when settings have not changed.
        /// </summary>
        public async Task<(string? BaseUrl, RenpyDiscoveryInfo? Info, string? Error)> ResolveEndpointAsync(string gameFolder, int configuredPort, bool forceRefresh = false)
        {
            var normalized = NormalizeGameFolder(gameFolder);
            if (!forceRefresh)
            {
                lock (_stateLock)
                {
                    if (_cachedBaseUrl is not null
                        && _cachedPort == configuredPort
                        && string.Equals(_cachedGameFolder, normalized, StringComparison.OrdinalIgnoreCase))
                    {
                        return (_cachedBaseUrl, null, null);
                    }
                }
            }

            var candidatePorts = new List<int>();

            if (!string.IsNullOrWhiteSpace(normalized))
            {
                var discoveryPath = Path.Combine(normalized, DiscoveryFilename);
                if (File.Exists(discoveryPath))
                {
                    try
                    {
                        var disc = JsonConvert.DeserializeObject<RenpyDiscoveryInfo>(File.ReadAllText(discoveryPath, Encoding.UTF8));
                        if (disc is not null && disc.Port is >= 1024 and <= 65535 && IsProcessAlive(disc.Pid))
                            candidatePorts.Add(disc.Port);
                    }
                    catch (Exception ex)
                    {
                        LLMEngine.Logger?.LogDebug(ex, "[RenPy] Failed to parse discovery file {Path}", discoveryPath);
                    }
                }
            }

            if (configuredPort is >= 1024 and <= 65535 && !candidatePorts.Contains(configuredPort))
                candidatePorts.Add(configuredPort);

            foreach (var port in candidatePorts)
            {
                var baseUrl = $"http://127.0.0.1:{port}";
                var health = await TryHealthAsync(baseUrl).ConfigureAwait(false);
                if (health is not null)
                {
                    lock (_stateLock)
                    {
                        _cachedBaseUrl = baseUrl;
                        _cachedGameFolder = normalized;
                        _cachedPort = configuredPort;
                    }
                    return (baseUrl, health, null);
                }
            }

            InvalidateEndpoint();

            if (string.IsNullOrWhiteSpace(normalized))
            {
                return (null, null,
                    $"No running Ren'Py game bridge responded on localhost:{configuredPort}. " +
                    "Configure the Ren'Py game folder in Settings -> Tools -> RenPy -> Configure... and start the game.");
            }

            var installedScript = GetInstalledBridgePath(normalized);
            if (!File.Exists(installedScript))
            {
                return (null, null,
                    $"The Ren'Py bridge script is not installed in '{Path.Combine(normalized, "game")}'. " +
                    "Open Settings -> Tools -> RenPy -> Configure... (with Auto-install enabled) and save, then start or restart the game.");
            }

            return (null, null,
                $"The Ren'Py bridge script is installed at '{installedScript}', but the game is not responding on localhost. " +
                "Start the game (or restart it if it was already running before the bridge script was installed).");
        }

        private void InvalidateEndpoint()
        {
            lock (_stateLock)
                _cachedBaseUrl = null;
        }

        /// <summary>
        /// Fetches the current Ren'Py screen state, tracking session restarts and dialogue deltas.
        /// </summary>
        public async Task<(RenpyGameState? State, string? Error)> GetStateAsync(string gameFolder, int configuredPort, bool consumeDelta = true)
        {
            var (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort).ConfigureAwait(false);
            if (baseUrl is null)
                return (null, err);

            int sinceSeq;
            lock (_stateLock)
                sinceSeq = _lastSeenSeq;

            var (state, reqErr, transportFailed) = await GetJsonAsync<RenpyGameState>($"{baseUrl}/state?since={sinceSeq}").ConfigureAwait(false);
            if (state is null && transportFailed)
            {
                InvalidateEndpoint();
                (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort, forceRefresh: true).ConfigureAwait(false);
                if (baseUrl is null)
                    return (null, err);
                (state, reqErr, _) = await GetJsonAsync<RenpyGameState>($"{baseUrl}/state?since={sinceSeq}").ConfigureAwait(false);
            }
            if (state is null)
                return (null, reqErr ?? "Failed to read game state from Ren'Py bridge.");
            if (!state.Ok)
                return (null, state.Error ?? "Ren'Py bridge returned an error while reading state.");

            // If the game restarted under a new session_id while we held a nonzero cursor,
            // re-read from seq 0 so we don't miss lines from the new session.
            bool restarted;
            lock (_stateLock)
                restarted = _sessionId is not null && !string.Equals(_sessionId, state.SessionId, StringComparison.Ordinal) && sinceSeq > 0;

            if (restarted)
            {
                lock (_stateLock)
                {
                    _sessionId = state.SessionId;
                    _lastSeenSeq = 0;
                    _lastMenuId = null;
                    _lastSelectableChoices = [];
                }
                (state, reqErr, _) = await GetJsonAsync<RenpyGameState>($"{baseUrl}/state?since=0").ConfigureAwait(false);
                if (state is null)
                    return (null, reqErr ?? "Failed to read game state after game restart.");
                if (!state.Ok)
                    return (null, state.Error ?? "Ren'Py bridge returned an error while reading state.");
            }

            lock (_stateLock)
            {
                _sessionId = state.SessionId;
                _lastMenuId = state.MenuId;
                _lastSelectableChoices = state.SelectableChoices is { Count: > 0 }
                    ? [.. state.SelectableChoices]
                    : [];
                if (consumeDelta && state.LatestSeq > _lastSeenSeq)
                    _lastSeenSeq = state.LatestSeq;
            }

            return (state, null);
        }

        /// <summary>
        /// Captures a PNG screenshot from Ren'Py and saves it to a unique timestamped temp file
        /// so earlier screenshots remain valid in chat history and WebUI thumbnails.
        /// </summary>
        public async Task<(string? FilePath, string? Error)> CaptureScreenshotAsync(string gameFolder, int configuredPort, int maxDim)
        {
            var (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort).ConfigureAwait(false);
            if (baseUrl is null)
                return (null, err);

            for (var attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    var url = maxDim > 0 ? $"{baseUrl}/screenshot?maxDim={maxDim}" : $"{baseUrl}/screenshot";
                    using var resp = await Http.GetAsync(url).ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode)
                    {
                        var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                        return (null, $"Screenshot failed (HTTP {(int)resp.StatusCode}): {ExtractErrorMessage(body)}");
                    }

                    var bytes = await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                    if (bytes.Length == 0)
                        return (null, "Ren'Py returned an empty screenshot.");

                    Directory.CreateDirectory(ScreenshotDir);
                    var fileName = $"shot_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.png";
                    var filePath = Path.Combine(ScreenshotDir, fileName);
                    await File.WriteAllBytesAsync(filePath, bytes).ConfigureAwait(false);
                    PruneOldScreenshots();
                    return (filePath, null);
                }
                catch (HttpRequestException ex) when (attempt == 0)
                {
                    LLMEngine.Logger?.LogDebug(ex, "[RenPy] Transient screenshot error, retrying once.");
                    InvalidateEndpoint();
                    await Task.Delay(100).ConfigureAwait(false);
                    (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort, forceRefresh: true).ConfigureAwait(false);
                    if (baseUrl is null)
                        return (null, err);
                }
                catch (Exception ex)
                {
                    return (null, $"Failed to capture screenshot: {FormatException(ex)}");
                }
            }

            return (null, "Failed to capture screenshot after retry.");
        }

        /// <summary>
        /// Retrieves recent dialogue history from Ren'Py's history list.
        /// </summary>
        public async Task<(RenpyHistoryResponse? History, string? Error)> GetHistoryAsync(string gameFolder, int configuredPort, int count)
        {
            var (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort).ConfigureAwait(false);
            if (baseUrl is null)
                return (null, err);

            var clamped = Math.Clamp(count, 1, 100);
            var (history, reqErr, transportFailed) = await GetJsonAsync<RenpyHistoryResponse>($"{baseUrl}/history?count={clamped}").ConfigureAwait(false);
            if (history is null && transportFailed)
            {
                InvalidateEndpoint();
                (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort, forceRefresh: true).ConfigureAwait(false);
                if (baseUrl is null)
                    return (null, err);
                (history, reqErr, _) = await GetJsonAsync<RenpyHistoryResponse>($"{baseUrl}/history?count={clamped}").ConfigureAwait(false);
            }
            if (history is null)
                return (null, reqErr ?? "Failed to fetch dialogue history.");
            if (!history.Ok)
                return (null, history.Error ?? "Ren'Py bridge returned an error while fetching history.");
            return (history, null);
        }

        /// <summary>
        /// Selects a currently visible selectable choice by its 1-based index, verifying both
        /// that a choice menu was recently observed (<c>menu_id</c>) and that the target choice
        /// matches <paramref name="expectedText"/> when provided.
        /// </summary>
        public async Task<(RenpySelectResponse? Result, string? Error)> SelectChoiceAsync(
            string gameFolder,
            int configuredPort,
            int choiceNumber,
            string? expectedText = null)
        {
            string? expectedMenuId;
            List<RenpyChoiceItem> cachedChoices;
            lock (_stateLock)
            {
                expectedMenuId = _lastMenuId;
                cachedChoices = [.. _lastSelectableChoices];
            }

            if (string.IsNullOrEmpty(expectedMenuId) || cachedChoices.Count == 0)
            {
                return (null,
                    "No active choice menu has been read yet (or the previous screen was dialogue/transition). " +
                    "Call RenpyReadScreen first to see the current numbered choices.");
            }

            var target = cachedChoices.FirstOrDefault(c => c.Index == choiceNumber);
            if (target is null)
            {
                var hint = FindMatchingChoiceHint(cachedChoices, expectedText);
                return (null,
                    $"Choice {choiceNumber} is out of range for the current menu (valid choices are 1 to {cachedChoices.Count}).{hint}");
            }

            if (!string.IsNullOrWhiteSpace(expectedText) && !ChoiceTextMatches(target.Caption, expectedText))
            {
                var hint = FindMatchingChoiceHint(cachedChoices, expectedText);
                return (null,
                    $"Choice mismatch: choice {choiceNumber} is \"{target.Caption}\", which does not match \"{expectedText.Trim()}\".{hint} " +
                    "Call RenpySelectChoice again with the correct choiceNumber and expectedText, or call RenpyReadScreen to refresh.");
            }

            var (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort).ConfigureAwait(false);
            if (baseUrl is null)
                return (null, err);

            var payload = new JObject
            {
                ["index"] = choiceNumber,
                ["menu_id"] = expectedMenuId
            };

            var (res, reqErr, transportFailed) = await PostJsonAsync<RenpySelectResponse>($"{baseUrl}/select", payload).ConfigureAwait(false);
            if (res is null)
            {
                if (transportFailed)
                    InvalidateEndpoint();
                return (null, reqErr ?? "Failed to send choice selection to Ren'Py.");
            }

            if (res.Selected || res.Stale)
            {
                lock (_stateLock)
                {
                    _lastMenuId = null;
                    _lastSelectableChoices = [];
                }
            }
            return (res, res.Selected ? null : (res.Error ?? "Choice could not be selected."));
        }

        private static string FindMatchingChoiceHint(List<RenpyChoiceItem> choices, string? expectedText)
        {
            if (string.IsNullOrWhiteSpace(expectedText))
                return string.Empty;
            var matches = choices.Where(c => ChoiceTextMatches(c.Caption, expectedText)).ToList();
            if (matches.Count == 1)
                return $" Did you mean choice {matches[0].Index}: \"{matches[0].Caption}\"?";
            return string.Empty;
        }

        private static bool ChoiceTextMatches(string caption, string expectedText)
        {
            var normCap = NormalizeForMatch(caption);
            var normExp = NormalizeForMatch(expectedText);
            if (string.IsNullOrEmpty(normExp))
                return true;
            if (string.IsNullOrEmpty(normCap))
                return false;

            if (normExp.Length >= 3 && (normCap.Contains(normExp, StringComparison.Ordinal) || normExp.Contains(normCap, StringComparison.Ordinal)))
                return true;

            var expTokens = normExp.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (expTokens.Length == 0)
                return true;

            var capTokenSet = normCap.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);
            var matched = expTokens.Count(capTokenSet.Contains);
            return matched * 5 >= expTokens.Length * 3; // >= 60% word overlap
        }

        private static string NormalizeForMatch(string text)
        {
            var sb = new StringBuilder(text.Length);
            var lastWasSpace = true;
            foreach (var ch in text)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(char.ToLowerInvariant(ch));
                    lastWasSpace = false;
                }
                else if (ch is '\'' or '\u2019' or '"' or '\u201C' or '\u201D')
                {
                    // Drop quotes/apostrophes so "''Okay, we've''" matches "Okay, we've" and "weve".
                }
                else if (!lastWasSpace)
                {
                    sb.Append(' ');
                    lastWasSpace = true;
                }
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// Advances dialogue by one step via Ren'Py's dismiss event, issuing a second dismiss
        /// automatically if the first one only finished revealing slow-typed text.
        /// </summary>
        public async Task<(RenpyAdvanceResponse? Result, string? Error)> AdvanceOnceAsync(string gameFolder, int configuredPort)
        {
            var (baseUrl, _, err) = await ResolveEndpointAsync(gameFolder, configuredPort).ConfigureAwait(false);
            if (baseUrl is null)
                return (null, err);

            var (res, reqErr, transportFailed) = await PostJsonAsync<RenpyAdvanceResponse>($"{baseUrl}/advance", payload: null).ConfigureAwait(false);
            if (res is null)
            {
                if (transportFailed)
                    InvalidateEndpoint();
                return (null, reqErr ?? "Failed to send advance signal to Ren'Py.");
            }
            if (!res.Advanced)
                return (res, res.Error ?? "Could not advance dialogue.");

            // If slow-text (CPS) was still typing, the first dismiss only completes the line.
            // Wait briefly and check if dialogue actually moved; if not, send one more dismiss.
            await Task.Delay(140).ConfigureAwait(false);
            var (peek, _, _) = await GetJsonAsync<RenpyGameState>($"{baseUrl}/state?since={res.Seq}").ConfigureAwait(false);
            if (peek is not null && peek.Ok && string.Equals(peek.Mode, "dialogue", StringComparison.Ordinal) && peek.LatestSeq == res.Seq)
            {
                await PostJsonAsync<RenpyAdvanceResponse>($"{baseUrl}/advance", payload: null).ConfigureAwait(false);
            }

            return (res, null);
        }

        private static async Task<RenpyDiscoveryInfo?> TryHealthAsync(string baseUrl)
        {
            try
            {
                using var resp = await Http.GetAsync($"{baseUrl}/health").ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    return null;
                var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                var obj = JObject.Parse(body);
                if (obj.Value<bool?>("ok") != true)
                    return null;
                return obj.ToObject<RenpyDiscoveryInfo>();
            }
            catch
            {
                return null;
            }
        }

        private static async Task<(T? Value, string? Error, bool TransportFailed)> GetJsonAsync<T>(string url) where T : class
        {
            for (var attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    using var resp = await Http.GetAsync(url).ConfigureAwait(false);
                    var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!resp.IsSuccessStatusCode)
                        return (null, $"Ren'Py bridge HTTP {(int)resp.StatusCode}: {ExtractErrorMessage(body)}", false);
                    return (JsonConvert.DeserializeObject<T>(body), null, false);
                }
                catch (TaskCanceledException)
                {
                    return (null, "Timed out waiting for a response from the Ren'Py game.", false);
                }
                catch (HttpRequestException ex) when (attempt == 0)
                {
                    LLMEngine.Logger?.LogDebug(ex, "[RenPy] Transient HTTP GET error on {Url}, retrying once.", url);
                    await Task.Delay(100).ConfigureAwait(false);
                }
                catch (HttpRequestException ex)
                {
                    return (null, $"Error communicating with Ren'Py bridge: {FormatException(ex)}", true);
                }
                catch (Exception ex)
                {
                    return (null, $"Error communicating with Ren'Py bridge: {FormatException(ex)}", false);
                }
            }
            return (null, "Error communicating with Ren'Py bridge after retry.", true);
        }

        private static async Task<(T? Value, string? Error, bool TransportFailed)> PostJsonAsync<T>(string url, JObject? payload) where T : class
        {
            try
            {
                using HttpContent content = payload is not null
                    ? new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json")
                    : new ByteArrayContent([]);
                using var resp = await Http.PostAsync(url, content).ConfigureAwait(false);
                var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    return (null, $"Ren'Py bridge HTTP {(int)resp.StatusCode}: {ExtractErrorMessage(body)}", false);
                return (JsonConvert.DeserializeObject<T>(body), null, false);
            }
            catch (TaskCanceledException)
            {
                return (null, "Timed out waiting for a response from the Ren'Py game.", false);
            }
            catch (HttpRequestException ex)
            {
                return (null, $"Error communicating with Ren'Py bridge: {FormatException(ex)}", true);
            }
            catch (Exception ex)
            {
                return (null, $"Error communicating with Ren'Py bridge: {FormatException(ex)}", false);
            }
        }

        private static string FormatException(Exception ex) =>
            ex.InnerException is not null && !string.IsNullOrWhiteSpace(ex.InnerException.Message)
                ? $"{ex.Message} ({ex.InnerException.Message})"
                : ex.Message;

        private static string ExtractErrorMessage(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return "Empty response.";
            try
            {
                var obj = JObject.Parse(body);
                var err = obj.Value<string>("error");
                if (!string.IsNullOrWhiteSpace(err))
                    return err;
            }
            catch
            {
                // Fall back to raw text.
            }
            return body.Length > 200 ? body[..200] : body;
        }

        private static bool IsProcessAlive(int pid)
        {
            if (pid <= 0)
                return false;
            try
            {
                using var proc = Process.GetProcessById(pid);
                return !proc.HasExited;
            }
            catch
            {
                return false;
            }
        }

        private static void PruneOldScreenshots()
        {
            try
            {
                var files = new DirectoryInfo(ScreenshotDir)
                    .GetFiles("shot_*.png")
                    .OrderByDescending(f => f.CreationTimeUtc)
                    .Skip(MaxCachedScreenshots)
                    .ToList();
                foreach (var file in files)
                {
                    try { file.Delete(); } catch { }
                }
            }
            catch
            {
                // Best-effort cleanup only.
            }
        }
    }
}
