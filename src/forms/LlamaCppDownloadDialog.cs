using LetheChat.Controls;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LetheChat.Forms
{
    /// <summary>
    /// Compact dialog for downloading or updating llama.cpp from GitHub releases,
    /// launched from Settings -> Backend.
    /// </summary>
    public sealed class LlamaCppDownloadDialog : Form
    {
        private readonly GpuDetectionResult _gpuInfo;
        private readonly CancellationTokenSource _lifetimeCts = new();
        private LlamaReleaseInfo? _releaseInfo;
        private CancellationTokenSource? _downloadCts;
        private bool _isDownloading;

        private Label _lblGpuHint = null!;
        private Label _lblRelease = null!;
        private ComboBox _cbBuilds = null!;
        private Label _lblBuildDesc = null!;
        private TextBox _edInstallDir = null!;
        private Button _btBrowseDir = null!;
        private Panel _progressTrack = null!;
        private int _progressPercent;
        private Label _lblStatus = null!;
        private Button _btDownload = null!;
        private Button _btClose = null!;
        private Button _btRefresh = null!;
        private LinkLabel _lnkReleases = null!;

        /// <summary>
        /// Resulting path to llama-server.exe (relative if inside app directory) when DialogResult == OK.
        /// </summary>
        public string? InstalledServerPath { get; private set; }

        public LlamaCppDownloadDialog(string? currentServerPath = null)
        {
            _gpuInfo = LlamaCppDownloader.DetectGpus();

            Text = "Download / Update llama.cpp";
            Size = new Size(600, 405);
            MinimumSize = new Size(560, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;

            BuildUi(currentServerPath);
            ThemeManager.ApplyToForm(this);
            ApplyCustomAccentStyling();

            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape && !_isDownloading)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };
            FormClosing += (_, e) =>
            {
                if (_isDownloading)
                {
                    _downloadCts?.Cancel();
                    e.Cancel = true;
                    return;
                }
                _lifetimeCts.Cancel();
            };
            FormClosed += (_, _) => _lifetimeCts.Dispose();
            Shown += async (_, _) => await LoadReleaseInfoAsync();
        }

        private void BuildUi(string? currentServerPath)
        {
            string defaultDir = LlamaCppDownloader.DefaultInstallDirectory;
            if (!string.IsNullOrWhiteSpace(currentServerPath))
            {
                try
                {
                    var existingDir = Path.GetDirectoryName(Path.GetFullPath(currentServerPath));
                    if (!string.IsNullOrWhiteSpace(existingDir) && Directory.Exists(existingDir))
                        defaultDir = existingDir;
                }
                catch { }
            }

            var root = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 14)
            };

            var lblTitle = new Label
            {
                Text = "Download Official Windows llama.cpp",
                Font = new Font("Segoe UI Semibold", 12.5F),
                AutoSize = true,
                Location = new Point(18, 14),
                Tag = "no-theme"
            };

            _lblGpuHint = new Label
            {
                Text = $"Detected GPU: {_gpuInfo.PrimaryGpuName}",
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(18, 42),
                Tag = "no-theme"
            };

            _lblRelease = new Label
            {
                Text = "Checking latest GitHub release...",
                Font = new Font("Segoe UI Semibold", 9F),
                Location = new Point(18, 70),
                Size = new Size(455, 22),
                Tag = "no-theme"
            };

            _btRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(482, 66),
                Size = new Size(84, 26),
                FlatStyle = FlatStyle.Flat
            };
            _btRefresh.Click += async (_, _) => await LoadReleaseInfoAsync();

            var lblBuild = new Label
            {
                Text = "Select package for your hardware:",
                AutoSize = true,
                Location = new Point(18, 102)
            };

            _cbBuilds = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(18, 123),
                Size = new Size(548, 26)
            };
            _cbBuilds.SelectedIndexChanged += (_, _) => UpdateBuildDescription();

            _lblBuildDesc = new Label
            {
                Text = string.Empty,
                Location = new Point(18, 154),
                Size = new Size(548, 36),
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme"
            };

            var lblDest = new Label
            {
                Text = "Install folder (existing llama.cpp files in this folder will be updated):",
                AutoSize = true,
                Location = new Point(18, 198)
            };

            _edInstallDir = new TextBox
            {
                Text = defaultDir,
                Location = new Point(18, 219),
                Size = new Size(456, 24)
            };

            _btBrowseDir = new Button
            {
                Text = "Browse...",
                Location = new Point(482, 218),
                Size = new Size(84, 25),
                FlatStyle = FlatStyle.Flat
            };
            _btBrowseDir.Click += (_, _) =>
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Select folder to install llama.cpp",
                    UseDescriptionForTitle = true,
                    InitialDirectory = Directory.Exists(_edInstallDir.Text) ? _edInstallDir.Text : AppDomain.CurrentDomain.BaseDirectory
                };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    _edInstallDir.Text = dlg.SelectedPath;
            };

            _progressTrack = new Panel
            {
                Location = new Point(18, 260),
                Size = new Size(548, 14),
                Tag = "no-theme"
            };
            _progressTrack.Paint += ProgressTrack_Paint;

            _lblStatus = new Label
            {
                Text = "Ready to download.",
                Location = new Point(18, 280),
                Size = new Size(548, 20),
                Font = new Font("Segoe UI", 8.5F),
                Tag = "no-theme"
            };

            _lnkReleases = new LinkLabel
            {
                Text = "Open ggml-org/llama.cpp Releases in browser",
                AutoSize = true,
                Location = new Point(18, 326),
                Tag = "no-theme"
            };
            _lnkReleases.LinkClicked += (_, _) =>
            {
                try
                {
                    var url = _releaseInfo?.ReleasePageUrl ?? LlamaCppDownloader.ReleasesPageUrl;
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch { }
            };

            _btDownload = new Button
            {
                Text = "Download & Install",
                Location = new Point(322, 318),
                Size = new Size(150, 32),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.25F),
                Enabled = false,
                Tag = "no-theme"
            };
            _btDownload.Click += BtDownload_Click;

            _btClose = new Button
            {
                Text = "Close",
                Location = new Point(480, 318),
                Size = new Size(86, 32),
                FlatStyle = FlatStyle.Flat
            };
            _btClose.Click += (_, _) =>
            {
                if (_isDownloading)
                {
                    _downloadCts?.Cancel();
                }
                else
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };

            root.Controls.AddRange([
                lblTitle, _lblGpuHint, _lblRelease, _btRefresh,
                lblBuild, _cbBuilds, _lblBuildDesc,
                lblDest, _edInstallDir, _btBrowseDir,
                _progressTrack, _lblStatus,
                _lnkReleases, _btDownload, _btClose
            ]);

            Controls.Add(root);
        }

        private void ApplyCustomAccentStyling()
        {
            var theme = ThemeManager.CurrentTheme;
            bool isDark = theme.Name.Equals("Dark", StringComparison.OrdinalIgnoreCase);

            foreach (Control c in Controls[0].Controls)
            {
                if (c is Label lbl && lbl.Tag is string t && t == "no-theme")
                {
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = lbl == _lblGpuHint || lbl == _lblBuildDesc || lbl == _lblStatus
                        ? theme.TextMuted
                        : theme.TextPrimary;
                }
            }

            _lblRelease.ForeColor = isDark ? Color.FromArgb(0x6C, 0xB8, 0xFF) : Color.FromArgb(0x1E, 0x62, 0xB5);
            _lnkReleases.LinkColor = isDark ? Color.FromArgb(0x6C, 0xB8, 0xFF) : Color.FromArgb(0x1E, 0x62, 0xB5);
            _lnkReleases.ActiveLinkColor = _lnkReleases.LinkColor;
            _lnkReleases.VisitedLinkColor = _lnkReleases.LinkColor;
            _lnkReleases.BackColor = Color.Transparent;

            StyleDownloadButton();
        }

        private void ProgressTrack_Paint(object? sender, PaintEventArgs e)
        {
            var theme = ThemeManager.CurrentTheme;
            bool isDark = theme.Name.Equals("Dark", StringComparison.OrdinalIgnoreCase);
            var g = e.Graphics;
            var rect = _progressTrack.ClientRectangle;

            using var bgBrush = new SolidBrush(isDark ? Color.FromArgb(0x2F, 0x31, 0x38) : Color.FromArgb(0xDE, 0xE2, 0xE6));
            g.FillRectangle(bgBrush, rect);

            if (_progressPercent > 0)
            {
                int fillW = Math.Max(2, (int)(rect.Width * (_progressPercent / 100.0)));
                using var fillBrush = new SolidBrush(Color.FromArgb(0x36, 0xA0, 0x5B));
                g.FillRectangle(fillBrush, new Rectangle(0, 0, fillW, rect.Height));
            }

            using var borderPen = new Pen(theme.Border);
            g.DrawRectangle(borderPen, new Rectangle(0, 0, rect.Width - 1, rect.Height - 1));
        }

        private void StyleDownloadButton()
        {
            var theme = ThemeManager.CurrentTheme;
            bool isDark = theme.Name.Equals("Dark", StringComparison.OrdinalIgnoreCase);
            if (_btDownload.Enabled)
            {
                _btDownload.BackColor = Color.FromArgb(0x2E, 0x8B, 0x57);
                _btDownload.ForeColor = Color.White;
                _btDownload.FlatAppearance.BorderColor = Color.FromArgb(0x23, 0x6D, 0x43);
            }
            else
            {
                _btDownload.BackColor = isDark ? Color.FromArgb(0x2F, 0x32, 0x39) : Color.FromArgb(0xDF, 0xE3, 0xE8);
                _btDownload.ForeColor = theme.TextMuted;
                _btDownload.FlatAppearance.BorderColor = theme.Border;
            }
            _btDownload.FlatAppearance.BorderSize = 1;
        }

        private void SetAutoDownloadAvailable(bool available)
        {
            _cbBuilds.Enabled = available && !_isDownloading;
            _edInstallDir.Enabled = available && !_isDownloading;
            _btBrowseDir.Enabled = available && !_isDownloading;
            _btDownload.Enabled = available && !_isDownloading && _cbBuilds.SelectedItem != null;
            StyleDownloadButton();
        }

        private async Task LoadReleaseInfoAsync()
        {
            _btRefresh.Enabled = false;
            _cbBuilds.Items.Clear();
            SetAutoDownloadAvailable(false);
            _lblRelease.Text = "Checking latest GitHub release...";
            _lblBuildDesc.Text = string.Empty;
            _lblStatus.Text = "Contacting GitHub...";

            try
            {
                _releaseInfo = await LlamaCppDownloader.FetchLatestReleaseAsync(_gpuInfo, _lifetimeCts.Token);
                if (IsDisposed) return;

                _lblRelease.Text = $"Latest official release: {_releaseInfo.DisplayVersion}";

                foreach (var build in _releaseInfo.Builds)
                    _cbBuilds.Items.Add(build);

                if (_cbBuilds.Items.Count > 0)
                {
                    _cbBuilds.SelectedIndex = 0;
                    SetAutoDownloadAvailable(true);
                    _lblStatus.Text = "Ready to download.";
                }
                else
                {
                    SetAutoDownloadAvailable(false);
                    _lblBuildDesc.Text = "No compatible Windows packages were found in this release.";
                    _lblStatus.Text = "Automatic download unavailable for this release.";
                }
            }
            catch (OperationCanceledException)
            {
                // Dialog closing
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _releaseInfo = null;
                SetAutoDownloadAvailable(false);
                _lblRelease.Text = "Offline / GitHub unreachable";
                _lblBuildDesc.Text = "Check your internet connection and click Refresh, or download manually via the Releases link below.";
                _lblStatus.Text = ex.Message;
            }
            finally
            {
                if (!IsDisposed)
                    _btRefresh.Enabled = !_isDownloading;
            }
        }

        private void UpdateBuildDescription()
        {
            if (_cbBuilds.SelectedItem is LlamaBuildOption opt)
                _lblBuildDesc.Text = opt.Description;
            else
                _lblBuildDesc.Text = string.Empty;
        }

        private async void BtDownload_Click(object? sender, EventArgs e)
        {
            if (_cbBuilds.SelectedItem is not LlamaBuildOption build)
                return;

            var destDir = _edInstallDir.Text.Trim();
            if (string.IsNullOrWhiteSpace(destDir))
            {
                MessageBox.Show(this, "Please select an installation folder.", "Missing Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isDownloading = true;
            _downloadCts = new CancellationTokenSource();
            SetBusyUi(true);

            var progress = new Progress<LlamaDownloadProgress>(p =>
            {
                _progressPercent = p.Percent;
                _progressTrack.Invalidate();

                if (p.TotalBytes > 0 && p.SpeedBytesPerSecond > 0)
                {
                    double speedMb = p.SpeedBytesPerSecond / (1024.0 * 1024.0);
                    _lblStatus.Text = $"{p.Stage} ({LlamaBuildOption.FormatBytes(p.BytesDownloaded)} / {LlamaBuildOption.FormatBytes(p.TotalBytes)}, {speedMb:F1} MB/s)";
                }
                else
                {
                    _lblStatus.Text = p.Stage;
                }
            });

            try
            {
                var fullExePath = await LlamaCppDownloader.DownloadAndInstallAsync(build, destDir, progress, _downloadCts.Token);
                InstalledServerPath = LlamaCppDownloader.ToPortablePathIfLocal(fullExePath);
                _isDownloading = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (OperationCanceledException)
            {
                _progressPercent = 0;
                _progressTrack.Invalidate();
                _lblStatus.Text = "Download cancelled.";
            }
            catch (Exception ex)
            {
                _progressPercent = 0;
                _progressTrack.Invalidate();
                _lblStatus.Text = $"Download failed: {ex.Message}";
                MessageBox.Show(this, $"Could not install llama.cpp:\n\n{ex.Message}", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDownloading = false;
                _downloadCts?.Dispose();
                _downloadCts = null;
                if (!IsDisposed)
                    SetBusyUi(false);
            }
        }

        private void SetBusyUi(bool busy)
        {
            bool hasBuilds = _cbBuilds.Items.Count > 0;
            _btDownload.Enabled = !busy && hasBuilds && _cbBuilds.SelectedItem != null;
            StyleDownloadButton();
            _btRefresh.Enabled = !busy;
            _cbBuilds.Enabled = !busy && hasBuilds;
            _edInstallDir.Enabled = !busy && hasBuilds;
            _btBrowseDir.Enabled = !busy && hasBuilds;
            _btClose.Text = busy ? "Cancel" : "Close";
        }
    }
}
