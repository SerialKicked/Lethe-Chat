using LetheAISharp;
using LetheAISharp.Agent;
using LetheChat.Controls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace LetheChat.Forms
{
    /// <summary>Generic editor for a character's per-task <see cref="AgentTaskSetting"/> values.</summary>
    public sealed class AgentTaskSettingsForm : Form
    {
        private enum SettingFieldKind
        {
            Boolean,
            Integer,
            Float,
            DateTime,
            TimeSpan,
            Guid,
            Text,
            MultilineText,
            Json,
            Null
        }

        private sealed record FieldDescriptor(
            string Key,
            SettingFieldKind Kind,
            JToken? DefaultValue,
            JToken? InitialValue);

        private const string DateTimeDisplayFormat = "yyyy-MM-dd HH:mm:ss";

        private readonly string _characterUniqueName;
        private readonly string _characterDisplayName;
        private readonly string _taskId;
        private readonly string _ability;
        private readonly string _description;
        private readonly AgentTaskSetting _defaults;
        private readonly List<FieldDescriptor> _fields;
        private readonly Dictionary<string, Control> _editors = [];
        private readonly List<TextBox> _monoEditors = [];
        private readonly ToolTip _toolTip = new();
        private readonly Label _errorLabel = new();
        private readonly Button _okButton = new();
        private readonly Button _resetButton = new();

        public AgentTaskSettingsForm(string characterUniqueName, string characterDisplayName, string taskId)
        {
            if (string.IsNullOrWhiteSpace(characterUniqueName))
                throw new ArgumentException("Character unique name cannot be empty.", nameof(characterUniqueName));
            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty.", nameof(taskId));

            _characterUniqueName = characterUniqueName;
            _characterDisplayName = string.IsNullOrWhiteSpace(characterDisplayName) ? characterUniqueName : characterDisplayName;
            _taskId = taskId;

            var plugin = AgentRuntime.GetRegisteredPlugin(taskId);
            _ability = plugin?.Ability ?? string.Empty;
            _description = plugin?.Description ?? string.Empty;
            _defaults = plugin?.GetDefaultSettings() ?? new AgentTaskSetting();
            var stored = AgentRuntime.LoadTaskSetting(characterUniqueName, taskId);
            _fields = BuildFieldDescriptors(_defaults, stored);

            Text = $"{_taskId} Settings ({_characterDisplayName})";
            Size = new Size(720, 560);
            MinimumSize = new Size(520, 360);
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            KeyPreview = true;

            BuildInterface();
            ThemeManager.ApplyToForm(this);
            _errorLabel.ForeColor = Color.IndianRed;
            foreach (var tb in _monoEditors)
                tb.Font = ThemeManager.CurrentTheme.Mono;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _toolTip.Dispose();
            base.Dispose(disposing);
        }

        private static List<FieldDescriptor> BuildFieldDescriptors(AgentTaskSetting defaults, AgentTaskSetting? stored)
        {
            var result = new List<FieldDescriptor>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var kvp in defaults.Settings)
            {
                seen.Add(kvp.Key);
                JToken? current = stored != null && stored.Settings.TryGetValue(kvp.Key, out var storedToken)
                    ? storedToken
                    : kvp.Value;
                var kind = DetectKind(kvp.Value, current);
                result.Add(new FieldDescriptor(kvp.Key, kind, kvp.Value, current));
            }

            if (stored != null)
            {
                foreach (var kvp in stored.Settings)
                {
                    if (!seen.Add(kvp.Key))
                        continue;
                    var kind = DetectKind(null, kvp.Value);
                    result.Add(new FieldDescriptor(kvp.Key, kind, null, kvp.Value));
                }
            }

            return result;
        }

        private static SettingFieldKind DetectKind(JToken? defaultToken, JToken? currentToken)
        {
            // Prefer the strongly-typed default token from GetDefaultSettings() when available,
            // because JSON round-tripping turns TimeSpan and Guid into JTokenType.String.
            if (defaultToken is not null && defaultToken.Type != JTokenType.Null && defaultToken.Type != JTokenType.Undefined)
            {
                return defaultToken.Type switch
                {
                    JTokenType.Boolean => SettingFieldKind.Boolean,
                    JTokenType.Integer => SettingFieldKind.Integer,
                    JTokenType.Float => SettingFieldKind.Float,
                    JTokenType.Date => SettingFieldKind.DateTime,
                    JTokenType.TimeSpan => SettingFieldKind.TimeSpan,
                    JTokenType.Guid => SettingFieldKind.Guid,
                    JTokenType.Object or JTokenType.Array => SettingFieldKind.Json,
                    JTokenType.String => IsMultilineString(defaultToken, currentToken)
                        ? SettingFieldKind.MultilineText
                        : SettingFieldKind.Text,
                    _ => SettingFieldKind.Text
                };
            }

            if (currentToken is null || currentToken.Type == JTokenType.Null || currentToken.Type == JTokenType.Undefined)
                return SettingFieldKind.Null;

            switch (currentToken.Type)
            {
                case JTokenType.Boolean:
                    return SettingFieldKind.Boolean;
                case JTokenType.Integer:
                    return SettingFieldKind.Integer;
                case JTokenType.Float:
                    return SettingFieldKind.Float;
                case JTokenType.Date:
                    return SettingFieldKind.DateTime;
                case JTokenType.TimeSpan:
                    return SettingFieldKind.TimeSpan;
                case JTokenType.Guid:
                    return SettingFieldKind.Guid;
                case JTokenType.Object:
                case JTokenType.Array:
                    return SettingFieldKind.Json;
                case JTokenType.String:
                {
                    var text = currentToken.Value<string>() ?? string.Empty;
                    if (Guid.TryParseExact(text, "D", out _))
                        return SettingFieldKind.Guid;
                    if (text.Contains(':') && TimeSpan.TryParseExact(text, "c", CultureInfo.InvariantCulture, out _))
                        return SettingFieldKind.TimeSpan;
                    return IsMultilineString(null, currentToken)
                        ? SettingFieldKind.MultilineText
                        : SettingFieldKind.Text;
                }
                default:
                    return SettingFieldKind.Text;
            }
        }

        private static bool IsMultilineString(JToken? defaultToken, JToken? currentToken)
        {
            static bool LooksLongOrMultiline(JToken? token)
            {
                if (token is null || token.Type != JTokenType.String)
                    return false;
                var s = token.Value<string>() ?? string.Empty;
                return s.Contains('\n') || s.Contains('\r') || s.Length > 80;
            }
            return LooksLongOrMultiline(defaultToken) || LooksLongOrMultiline(currentToken);
        }

        private void BuildInterface()
        {
            var titleText = string.IsNullOrWhiteSpace(_ability)
                ? $"{_taskId} settings for {_characterDisplayName} are saved when you click OK."
                : $"{_taskId} ({_ability}) — settings for {_characterDisplayName} are saved when you click OK.";

            var title = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(14, 12, 14, 4),
                AutoEllipsis = true,
                Text = titleText
            };
            if (!string.IsNullOrWhiteSpace(_description))
                _toolTip.SetToolTip(title, _description);

            _errorLabel.Dock = DockStyle.Bottom;
            _errorLabel.Height = 42;
            _errorLabel.Padding = new Padding(14, 8, 14, 4);
            _errorLabel.ForeColor = Color.IndianRed;
            _errorLabel.Visible = false;

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(12, 8, 12, 8)
            };

            var leftButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            _resetButton.Text = "Reset Defaults";
            _resetButton.Width = 128;
            _resetButton.Height = 29;
            _resetButton.Margin = new Padding(0, 2, 0, 0);
            _resetButton.FlatStyle = FlatStyle.Flat;
            _resetButton.Enabled = _defaults.Settings.Count > 0;
            _resetButton.Click += ResetButton_Click;
            _toolTip.SetToolTip(_resetButton, "Reset fields back to this task's default values (not saved until you click OK).");
            leftButtons.Controls.Add(_resetButton);

            var rightButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            var cancelButton = new Button
            {
                Text = "Cancel",
                Width = 110,
                Height = 29,
                Margin = new Padding(8, 2, 0, 0),
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat
            };
            _okButton.Text = "OK";
            _okButton.Width = 110;
            _okButton.Height = 29;
            _okButton.Margin = new Padding(8, 2, 0, 0);
            _okButton.BackColor = Color.DarkSeaGreen;
            _okButton.ForeColor = Color.Black;
            _okButton.FlatStyle = FlatStyle.Flat;
            _okButton.Tag = "no-theme";
            _okButton.Enabled = _fields.Count > 0;
            _okButton.Click += OkButton_Click;
            rightButtons.Controls.Add(cancelButton);
            rightButtons.Controls.Add(_okButton);

            footer.Controls.Add(leftButtons);
            footer.Controls.Add(rightButtons);

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(12, 4, 12, 12)
            };
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 0,
                Padding = new Padding(0, 0, 12, 0)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            if (_fields.Count == 0)
            {
                table.Controls.Add(new Label
                {
                    AutoSize = true,
                    Text = "This task has no stored settings.",
                    Padding = new Padding(8)
                }, 0, 0);
                table.SetColumnSpan(table.Controls[0], 2);
            }
            else
            {
                foreach (var field in _fields)
                    AddField(table, field);
            }
            scroll.Controls.Add(table);

            Controls.Add(scroll);
            Controls.Add(title);
            Controls.Add(_errorLabel);
            Controls.Add(footer);
            AcceptButton = _okButton;
            CancelButton = cancelButton;
        }

        private void AddField(TableLayoutPanel table, FieldDescriptor field)
        {
            var row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var label = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Text = field.Key,
                Margin = new Padding(8, 10, 12, 8),
                MaximumSize = new Size(210, 0)
            };
            var editor = CreateEditor(field);
            ApplyValueToEditor(field, editor, field.InitialValue);
            _editors[field.Key] = editor;

            var tooltip = BuildTooltip(field);
            _toolTip.SetToolTip(label, tooltip);
            _toolTip.SetToolTip(editor, tooltip);
            if (editor is Panel panel)
            {
                foreach (Control child in panel.Controls)
                {
                    if (child is TextBox)
                        _toolTip.SetToolTip(child, tooltip);
                }
            }

            table.Controls.Add(label, 0, row);
            table.Controls.Add(editor, 1, row);
        }

        private Control CreateEditor(FieldDescriptor field)
        {
            switch (field.Kind)
            {
                case SettingFieldKind.Boolean:
                    return new ModernCheckBox
                    {
                        Dock = DockStyle.Left,
                        Width = 32,
                        Height = 30,
                        Margin = new Padding(4)
                    };

                case SettingFieldKind.Integer:
                case SettingFieldKind.Float:
                    return new ModernNumericUpDown
                    {
                        Dock = DockStyle.Left,
                        Width = 180,
                        Height = 28,
                        Margin = new Padding(4),
                        Minimum = long.MinValue,
                        Maximum = long.MaxValue,
                        DecimalPlaces = field.Kind == SettingFieldKind.Float ? 4 : 0
                    };

                case SettingFieldKind.DateTime:
                    return CreateTextWithActionEditor(
                        "Reset",
                        "Reset to minimum date (0001-01-01 00:00:00) so the task can trigger immediately.",
                        tb => tb.Text = DateTime.MinValue.ToString(DateTimeDisplayFormat, CultureInfo.InvariantCulture));

                case SettingFieldKind.Guid:
                    return CreateTextWithActionEditor(
                        "Clear",
                        "Reset to empty GUID (00000000-0000-0000-0000-000000000000).",
                        tb => tb.Text = Guid.Empty.ToString("D"));

                case SettingFieldKind.Json:
                {
                    var tb = new TextBox
                    {
                        Dock = DockStyle.Fill,
                        Height = 110,
                        Multiline = true,
                        AcceptsReturn = true,
                        ScrollBars = ScrollBars.Vertical,
                        Margin = new Padding(4)
                    };
                    _monoEditors.Add(tb);
                    return tb;
                }

                case SettingFieldKind.MultilineText:
                    return new TextBox
                    {
                        Dock = DockStyle.Fill,
                        Height = 88,
                        Multiline = true,
                        AcceptsReturn = true,
                        ScrollBars = ScrollBars.Vertical,
                        Margin = new Padding(4)
                    };

                default:
                    return new TextBox
                    {
                        Dock = DockStyle.Fill,
                        Height = 28,
                        Margin = new Padding(4)
                    };
            }
        }

        private Control CreateTextWithActionEditor(string buttonText, string buttonTooltip, Action<TextBox> onClick)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 36,
                Padding = new Padding(4),
                Margin = new Padding(0)
            };
            var textBox = new TextBox
            {
                Dock = DockStyle.Fill
            };
            var spacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 6
            };
            var button = new Button
            {
                Dock = DockStyle.Right,
                Width = 72,
                Text = buttonText,
                FlatStyle = FlatStyle.Flat
            };
            _toolTip.SetToolTip(button, buttonTooltip);
            button.Click += (_, _) => onClick(textBox);

            panel.Controls.Add(textBox);
            panel.Controls.Add(spacer);
            panel.Controls.Add(button);
            return panel;
        }

        private static void ApplyValueToEditor(FieldDescriptor field, Control editor, JToken? token)
        {
            switch (field.Kind)
            {
                case SettingFieldKind.Boolean:
                    ((ModernCheckBox)editor).Checked = TryToBool(token);
                    break;

                case SettingFieldKind.Integer:
                case SettingFieldKind.Float:
                {
                    var numeric = (ModernNumericUpDown)editor;
                    numeric.Value = Math.Clamp(TryToDecimal(token), numeric.Minimum, numeric.Maximum);
                    break;
                }

                case SettingFieldKind.TimeSpan:
                    GetTextBox(editor).Text = FormatTimeSpan(token);
                    break;

                case SettingFieldKind.DateTime:
                    GetTextBox(editor).Text = FormatDateTime(token);
                    break;

                case SettingFieldKind.Guid:
                    GetTextBox(editor).Text = FormatGuid(token);
                    break;

                case SettingFieldKind.Json:
                    GetTextBox(editor).Text = token is null || token.Type == JTokenType.Null
                        ? string.Empty
                        : token.ToString(Formatting.Indented).ToWinFormat();
                    break;

                case SettingFieldKind.Null:
                    GetTextBox(editor).Text = token is null || token.Type == JTokenType.Null
                        ? string.Empty
                        : (token.Type == JTokenType.String ? token.Value<string>() : token.ToString())?.ToWinFormat() ?? string.Empty;
                    break;

                default:
                    GetTextBox(editor).Text = (token is null || token.Type == JTokenType.Null
                        ? string.Empty
                        : token.Type == JTokenType.String ? token.Value<string>() : token.ToString())?.ToWinFormat() ?? string.Empty;
                    break;
            }
        }

        private static TextBox GetTextBox(Control editor) =>
            editor is TextBox tb ? tb : editor.Controls.OfType<TextBox>().First();

        private static bool TryToBool(JToken? token)
        {
            if (token is null || token.Type == JTokenType.Null)
                return false;
            try { return token.ToObject<bool>(); }
            catch { return false; }
        }

        private static decimal TryToDecimal(JToken? token)
        {
            if (token is null || token.Type == JTokenType.Null)
                return 0m;
            try { return token.ToObject<decimal>(); }
            catch { return 0m; }
        }

        private static string FormatTimeSpan(JToken? token)
        {
            if (token is null || token.Type == JTokenType.Null)
                return TimeSpan.Zero.ToString("c", CultureInfo.InvariantCulture);
            try
            {
                return token.ToObject<TimeSpan>().ToString("c", CultureInfo.InvariantCulture);
            }
            catch
            {
                return token.ToString();
            }
        }

        private static string FormatDateTime(JToken? token)
        {
            if (token is null || token.Type == JTokenType.Null)
                return DateTime.MinValue.ToString(DateTimeDisplayFormat, CultureInfo.InvariantCulture);
            try
            {
                return token.ToObject<DateTime>().ToString(DateTimeDisplayFormat, CultureInfo.InvariantCulture);
            }
            catch
            {
                return token.ToString();
            }
        }

        private static string FormatGuid(JToken? token)
        {
            if (token is null || token.Type == JTokenType.Null)
                return Guid.Empty.ToString("D");
            try
            {
                return token.ToObject<Guid>().ToString("D");
            }
            catch
            {
                return token.ToString();
            }
        }

        private static string BuildTooltip(FieldDescriptor field)
        {
            var typeHelp = field.Kind switch
            {
                SettingFieldKind.Boolean => "Type: Boolean",
                SettingFieldKind.Integer => "Type: Integer",
                SettingFieldKind.Float => "Type: Number",
                SettingFieldKind.TimeSpan => "Type: TimeSpan — Duration in [d.]hh:mm:ss format (for example 04:00:00 or 1.00:00:00).",
                SettingFieldKind.DateTime => "Type: DateTime — Date and time (for example 2026-12-16 14:30:00 or 0001-01-01 00:00:00).",
                SettingFieldKind.Guid => "Type: Guid — Unique identifier (leave empty or click Clear to reset).",
                SettingFieldKind.Json => "Type: JSON — Must be valid JSON.",
                SettingFieldKind.Null => "Type: String (currently null)",
                _ => "Type: String"
            };

            if (field.DefaultValue is null)
                return typeHelp;

            var defaultPreview = field.Kind switch
            {
                SettingFieldKind.TimeSpan => FormatTimeSpan(field.DefaultValue),
                SettingFieldKind.DateTime => FormatDateTime(field.DefaultValue),
                SettingFieldKind.Guid => FormatGuid(field.DefaultValue),
                _ => field.DefaultValue.Type == JTokenType.String
                    ? field.DefaultValue.Value<string>() ?? string.Empty
                    : field.DefaultValue.ToString(Formatting.None)
            };
            if (defaultPreview.Length > 120)
                defaultPreview = defaultPreview[..120] + "...";

            return $"{typeHelp}{Environment.NewLine}Default: {defaultPreview}";
        }

        private bool TryCollectSettings(out AgentTaskSetting result, out string? errorMessage, out string? errorKey)
        {
            result = new AgentTaskSetting { PluginId = _taskId };
            errorMessage = null;
            errorKey = null;

            foreach (var field in _fields)
            {
                if (!_editors.TryGetValue(field.Key, out var editor))
                    continue;

                switch (field.Kind)
                {
                    case SettingFieldKind.Boolean:
                        result.Settings[field.Key] = new JValue(((ModernCheckBox)editor).Checked);
                        break;

                    case SettingFieldKind.Integer:
                        result.Settings[field.Key] = new JValue(decimal.ToInt64(((ModernNumericUpDown)editor).Value));
                        break;

                    case SettingFieldKind.Float:
                        result.Settings[field.Key] = new JValue(((ModernNumericUpDown)editor).Value);
                        break;

                    case SettingFieldKind.TimeSpan:
                    {
                        var text = GetTextBox(editor).Text.Trim();
                        if (!TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out var ts))
                        {
                            errorMessage = $"'{field.Key}' must be a valid duration (for example 04:00:00 or 1.00:00:00).";
                            errorKey = field.Key;
                            return false;
                        }
                        result.Settings[field.Key] = JToken.FromObject(ts);
                        break;
                    }

                    case SettingFieldKind.DateTime:
                    {
                        var text = GetTextBox(editor).Text.Trim();
                        if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt) &&
                            !DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out dt))
                        {
                            errorMessage = $"'{field.Key}' must be a valid date/time (for example 2026-12-16 14:30:00).";
                            errorKey = field.Key;
                            return false;
                        }
                        result.Settings[field.Key] = JToken.FromObject(dt);
                        break;
                    }

                    case SettingFieldKind.Guid:
                    {
                        var text = GetTextBox(editor).Text.Trim();
                        if (string.IsNullOrEmpty(text))
                        {
                            result.Settings[field.Key] = JToken.FromObject(Guid.Empty);
                            break;
                        }
                        if (!Guid.TryParse(text, out var guid))
                        {
                            errorMessage = $"'{field.Key}' must be a valid GUID (or leave empty to clear).";
                            errorKey = field.Key;
                            return false;
                        }
                        result.Settings[field.Key] = JToken.FromObject(guid);
                        break;
                    }

                    case SettingFieldKind.Json:
                    {
                        var text = GetTextBox(editor).Text.Trim();
                        if (string.IsNullOrEmpty(text))
                        {
                            result.Settings[field.Key] = JValue.CreateNull();
                            break;
                        }
                        try
                        {
                            result.Settings[field.Key] = JToken.Parse(text);
                        }
                        catch (JsonReaderException ex)
                        {
                            errorMessage = $"'{field.Key}' must be valid JSON: {ex.Message}";
                            errorKey = field.Key;
                            return false;
                        }
                        break;
                    }

                    case SettingFieldKind.Null:
                    {
                        var text = GetTextBox(editor).Text;
                        result.Settings[field.Key] = string.IsNullOrEmpty(text)
                            ? JValue.CreateNull()
                            : new JValue(text.ToLinuxFormat());
                        break;
                    }

                    default:
                        result.Settings[field.Key] = new JValue(GetTextBox(editor).Text.ToLinuxFormat());
                        break;
                }
            }

            return true;
        }

        private void ResetButton_Click(object? sender, EventArgs e)
        {
            _errorLabel.Visible = false;
            foreach (var field in _fields)
            {
                if (field.DefaultValue is null)
                    continue;
                if (_editors.TryGetValue(field.Key, out var editor))
                    ApplyValueToEditor(field, editor, field.DefaultValue);
            }
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            ValidateChildren();
            if (!TryCollectSettings(out var updated, out var errorMessage, out var errorKey))
            {
                ShowError(errorMessage ?? "Invalid task setting value.", errorKey);
                return;
            }

            try
            {
                AgentRuntime.SaveTaskSetting(_characterUniqueName, _taskId, updated);
            }
            catch (Exception ex)
            {
                ShowError($"Unable to save task settings: {ex.Message}", null);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowError(string message, string? settingKey)
        {
            _errorLabel.Text = message;
            _errorLabel.ForeColor = Color.IndianRed;
            _errorLabel.Visible = true;
            if (settingKey is not null && _editors.TryGetValue(settingKey, out var editor))
            {
                var focusTarget = editor is Panel ? editor.Controls.OfType<TextBox>().FirstOrDefault() ?? editor : editor;
                focusTarget.Focus();
            }
        }
    }
}
