using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LetheChat.Controls
{
    /// <summary>
    /// Modern, theme-aware bottom status bar displaying current session duration,
    /// raw session chat token fill against context limit (with visual warning when
    /// approaching capacity), last request total prompt tokens, and live status text.
    /// </summary>
    public sealed class SessionStatusBar : Control, IThemeAware
    {
        private ThemeManager.Theme _theme = ThemeManager.CurrentTheme;
        private int _sessionTokens;
        private TimeSpan _sessionDuration;
        private int _maxContext;
        private int _lastPromptTokens;
        private bool _hasSessionData;
        private bool _isBusy;
        private string _statusText = "Ready";

        private Font _badgeFont = new("Segoe UI Semibold", 8F);
        private Font _boldFont = new("Segoe UI Semibold", 8.5F);
        private Font _smallFont = new("Segoe UI", 8.5F);

        public bool ThemeProcessInnerComponent => false;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StatusText
        {
            get => _statusText;
            set
            {
                var next = value ?? string.Empty;
                if (_statusText == next)
                    return;
                _statusText = next;
                Invalidate();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy == value)
                    return;
                _isBusy = value;
                Invalidate();
            }
        }

        public SessionStatusBar()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Dock = DockStyle.Bottom;
            Height = 28;
            TabStop = false;
            ApplyTheme(ThemeManager.CurrentTheme);
        }

        public void ApplyTheme(ThemeManager.Theme theme)
        {
            _theme = theme;
            BackColor = theme.Panel;
            ForeColor = theme.TextPrimary;
            Invalidate();
        }

        public void UpdateSession(int sessionTokens, TimeSpan duration, int maxContext, int lastPromptTokens)
        {
            _sessionTokens = Math.Max(0, sessionTokens);
            _sessionDuration = duration < TimeSpan.Zero ? TimeSpan.Zero : duration;
            _maxContext = Math.Max(0, maxContext);
            _lastPromptTokens = Math.Max(0, lastPromptTokens);
            _hasSessionData = true;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _badgeFont.Dispose();
                _boldFont.Dispose();
                _smallFont.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool IsDarkTheme()
        {
            return _theme.Back.GetBrightness() < 0.5f;
        }

        private Color GetWarningColor()
        {
            return IsDarkTheme()
                ? Color.FromArgb(0xE8, 0x9F, 0x3C)
                : Color.FromArgb(0xC8, 0x6E, 0x00);
        }

        private Color GetSessionColor(double ratio)
        {
            if (_maxContext <= 0)
                return _theme.Success;
            if (ratio > 0.90)
                return _theme.Danger;
            if (ratio > 0.80)
                return GetWarningColor();
            return _theme.Success;
        }

        private static string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalMinutes < 1)
                return "<1m";
            if (duration.TotalHours < 1)
                return $"{(int)duration.TotalMinutes}m";
            if (duration.TotalDays < 1)
                return $"{duration.TotalHours:F1}h";
            return $"{duration.TotalDays:F1}d";
        }

        private static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            var d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            using (var bg = new SolidBrush(_theme.Panel))
                g.FillRectangle(bg, rect);

            using (var topBorder = new Pen(_theme.Border, 1f))
                g.DrawLine(topBorder, 0, 0, rect.Width, 0);

            int x = 12;
            int centerY = rect.Height / 2;

            double ratio = _maxContext > 0 ? (double)_sessionTokens / _maxContext : 0.0;
            Color sessionColor = GetSessionColor(ratio);

            // --- Segment 1: Session dot, duration, progress bar, raw token count ---
            const int dotSize = 7;
            using (var dotBrush = new SolidBrush(sessionColor))
                g.FillEllipse(dotBrush, x, centerY - (dotSize / 2), dotSize, dotSize);
            x += dotSize + 7;

            x = DrawText(g, "Session", _smallFont, _theme.TextMuted, x, rect.Height);
            x += 5;

            if (_hasSessionData)
            {
                x = DrawText(g, FormatDuration(_sessionDuration), _boldFont, _theme.TextPrimary, x, rect.Height);
                x += 10;

                // Mini progress bar
                if (_maxContext > 0 && rect.Width > 520)
                {
                    const int barW = 92;
                    const int barH = 8;
                    var barRect = new RectangleF(x, centerY - (barH / 2f), barW, barH);

                    using (var trackPath = CreateRoundedRect(barRect, 4f))
                    using (var trackBrush = new SolidBrush(_theme.Back))
                    using (var trackPen = new Pen(_theme.Border, 1f))
                    {
                        g.FillPath(trackBrush, trackPath);
                        g.DrawPath(trackPen, trackPath);
                    }

                    float clamped = (float)Math.Clamp(ratio, 0.0, 1.0);
                    if (_sessionTokens > 0)
                    {
                        float fillW = Math.Max(4f, barW * clamped);
                        var fillRect = new RectangleF(barRect.X, barRect.Y, Math.Min(barW, fillW), barH);
                        using var fillPath = CreateRoundedRect(fillRect, 4f);
                        using var fillBrush = new SolidBrush(sessionColor);
                        g.FillPath(fillBrush, fillPath);
                    }

                    x += barW + 8;
                }

                string tokText;
                if (_maxContext > 0)
                {
                    int pct = (int)Math.Round(ratio * 100.0);
                    tokText = $"{_sessionTokens:N0} / {_maxContext:N0} tok ({pct}%)";
                }
                else
                {
                    tokText = $"{_sessionTokens:N0} tok";
                }

                Color tokColor = ratio > 0.80 && _maxContext > 0 ? sessionColor : _theme.TextPrimary;
                x = DrawText(g, tokText, ratio > 0.80 && _maxContext > 0 ? _boldFont : _smallFont, tokColor, x, rect.Height);

                // Inline warning badge when session exceeds 80% or 90% of context
                if (_maxContext > 0 && ratio > 0.80)
                {
                    x += 8;
                    string badgeText = ratio > 0.90 ? "Start new session" : "New session soon";
                    var textSz = TextRenderer.MeasureText(g, badgeText, _badgeFont, Size.Empty, TextFormatFlags.NoPadding);
                    int badgeW = textSz.Width + 12;
                    int badgeH = 18;
                    var badgeRect = new RectangleF(x, centerY - (badgeH / 2f), badgeW, badgeH);

                    if (badgeRect.Right < rect.Width - 140)
                    {
                        using var badgePath = CreateRoundedRect(badgeRect, 9f);
                        using var badgeBg = new SolidBrush(Color.FromArgb(IsDarkTheme() ? 42 : 28, sessionColor));
                        using var badgePen = new Pen(Color.FromArgb(IsDarkTheme() ? 150 : 120, sessionColor), 1f);
                        g.FillPath(badgeBg, badgePath);
                        g.DrawPath(badgePen, badgePath);

                        TextRenderer.DrawText(
                            g,
                            badgeText,
                            _badgeFont,
                            Rectangle.Round(badgeRect),
                            sessionColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                        x += badgeW;
                    }
                }
            }
            else
            {
                x = DrawText(g, "—", _smallFont, _theme.TextMuted, x, rect.Height);
            }

            // --- Segment 2: Last Prompt Total (optional) ---
            if (_lastPromptTokens > 0 && rect.Width - x > 320)
            {
                x = DrawDivider(g, x + 12, rect.Height);
                x = DrawText(g, "Last prompt", _smallFont, _theme.TextMuted, x, rect.Height);
                x += 5;
                x = DrawText(g, $"{_lastPromptTokens:N0} tok", _smallFont, _theme.TextPrimary, x, rect.Height);
                if (_maxContext > 0)
                {
                    int promptPct = (int)Math.Round((double)_lastPromptTokens / _maxContext * 100.0);
                    x += 4;
                    x = DrawText(g, $"({promptPct}%)", _smallFont, _theme.TextMuted, x, rect.Height);
                }
            }

            // --- Segment 3: Live status / generation time / log tail ---
            if (rect.Width - x > 90)
            {
                x = DrawDivider(g, x + 12, rect.Height);

                bool active = _isBusy
                    || _statusText.StartsWith("Analyzing", StringComparison.OrdinalIgnoreCase)
                    || _statusText.StartsWith("Cancelling", StringComparison.OrdinalIgnoreCase)
                    || _statusText.StartsWith("Writing skill", StringComparison.OrdinalIgnoreCase);

                if (active)
                {
                    using var busyBrush = new SolidBrush(_theme.Accent);
                    g.FillEllipse(busyBrush, x, centerY - 3, 6, 6);
                    x += 12;
                }

                int availW = Math.Max(0, rect.Width - x - 12);
                if (availW > 10 && !string.IsNullOrEmpty(_statusText))
                {
                    var textRect = new Rectangle(x, 1, availW, rect.Height - 1);
                    TextRenderer.DrawText(
                        g,
                        _statusText,
                        _smallFont,
                        textRect,
                        active ? _theme.TextPrimary : _theme.TextMuted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                }
            }
        }

        private int DrawDivider(Graphics g, int x, int height)
        {
            using var pen = new Pen(_theme.Border, 1f);
            g.DrawLine(pen, x, 6, x, height - 6);
            return x + 13;
        }

        private static int DrawText(Graphics g, string text, Font font, Color color, int x, int height)
        {
            const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            var size = TextRenderer.MeasureText(g, text, font, Size.Empty, flags);
            var textRect = new Rectangle(x, 1, size.Width + 2, height - 1);
            TextRenderer.DrawText(g, text, font, textRect, color, flags);
            return x + size.Width;
        }
    }
}
