using LetheAISharp;
using LetheAISharp.Agent.Tools;
using LetheChat.Controls;
using Newtonsoft.Json.Linq;
using System.IO;

namespace LetheChat.Forms
{
    /// <summary>Generic, schema-driven editor for one tool library's settings.</summary>
    public sealed class ToolSettingsForm : Form
    {
        private readonly IToolSettingsProvider _provider;
        private readonly IReadOnlyList<ToolSettingDefinition> _schema;
        private readonly JObject _initialValues;
        private readonly Dictionary<string, Control> _editors = [];
        private readonly ToolTip _toolTip = new();
        private readonly Label _errorLabel = new();
        private readonly Button _okButton = new();

        public ToolSettingsForm(IToolSettingsProvider provider)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _schema = provider.GetSchema();
            _initialValues = provider.GetValues();

            Text = $"{provider.DisplayName} Settings";
            Size = new Size(720, 560);
            MinimumSize = new Size(520, 360);
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            KeyPreview = true;

            BuildInterface();
            ThemeManager.ApplyToForm(this);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _toolTip.Dispose();
            base.Dispose(disposing);
        }

        private void BuildInterface()
        {
            var title = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(14, 12, 14, 4),
                Text = $"{_provider.DisplayName} settings are saved when you click OK."
            };

            _errorLabel.Dock = DockStyle.Bottom;
            _errorLabel.Height = 42;
            _errorLabel.Padding = new Padding(14, 8, 14, 4);
            _errorLabel.ForeColor = Color.IndianRed;
            _errorLabel.Visible = false;

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12, 9, 12, 8),
                WrapContents = false
            };
            var cancelButton = new Button
            {
                Text = "Cancel",
                Width = 110,
                Height = 29,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat
            };
            _okButton.Text = "OK";
            _okButton.Width = 110;
            _okButton.Height = 29;
            _okButton.BackColor = Color.DarkSeaGreen;
            _okButton.ForeColor = Color.Black;
            _okButton.FlatStyle = FlatStyle.Flat;
            _okButton.Tag = "no-theme";
            _okButton.Enabled = _schema.Count > 0;
            _okButton.Click += OkButton_Click;
            buttons.Controls.Add(cancelButton);
            buttons.Controls.Add(_okButton);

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

            if (_schema.Count == 0)
            {
                table.Controls.Add(new Label
                {
                    AutoSize = true,
                    Text = "This tool library has no configurable settings.",
                    Padding = new Padding(8)
                }, 0, 0);
                table.SetColumnSpan(table.Controls[0], 2);
            }
            else
            {
                foreach (var field in _schema)
                    AddField(table, field);
            }
            scroll.Controls.Add(table);

            Controls.Add(scroll);
            Controls.Add(title);
            Controls.Add(_errorLabel);
            Controls.Add(buttons);
            AcceptButton = _okButton;
            CancelButton = cancelButton;
        }

        private void AddField(TableLayoutPanel table, ToolSettingDefinition field)
        {
            var row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var label = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Text = field.DisplayName,
                Margin = new Padding(8, 10, 12, 8),
                MaximumSize = new Size(210, 0)
            };
            var editor = CreateEditor(field);
            _editors[field.Key] = editor;
            if (!string.IsNullOrWhiteSpace(field.Description))
            {
                _toolTip.SetToolTip(label, field.Description);
                _toolTip.SetToolTip(editor, field.Description);
            }
            table.Controls.Add(label, 0, row);
            table.Controls.Add(editor, 1, row);
        }

        private Control CreateEditor(ToolSettingDefinition field)
        {
            switch (field.Editor)
            {
                case ToolSettingEditor.Boolean:
                    return new ModernCheckBox
                    {
                        Dock = DockStyle.Left,
                        Width = 32,
                        Height = 30,
                        Margin = new Padding(4),
                        Checked = GetValue(field)?.Value<bool>() ?? false
                    };
                case ToolSettingEditor.Integer:
                case ToolSettingEditor.Number:
                    return new ModernNumericUpDown
                    {
                        Dock = DockStyle.Left,
                        Width = 180,
                        Height = 28,
                        Margin = new Padding(4),
                        Minimum = field.Minimum ?? decimal.MinValue,
                        Maximum = field.Maximum ?? decimal.MaxValue,
                        DecimalPlaces = field.Editor == ToolSettingEditor.Number ? 4 : 0,
                        Value = GetNumericValue(field)
                    };
                case ToolSettingEditor.Choice:
                    var combo = new ModernComboBox
                    {
                        Dock = DockStyle.Fill,
                        Height = 28,
                        Margin = new Padding(4)
                    };
                    var selected = GetValue(field)?.Value<string>();
                    var selectedIndex = -1;
                    for (var i = 0; i < field.Choices.Count; i++)
                    {
                        combo.Items.Add(field.Choices[i].DisplayName);
                        if (string.Equals(field.Choices[i].Value, selected, StringComparison.Ordinal))
                            selectedIndex = i;
                    }
                    combo.SelectedIndex = selectedIndex >= 0 ? selectedIndex : field.Choices.Count > 0 ? 0 : -1;
                    return combo;
                case ToolSettingEditor.FilePath:
                case ToolSettingEditor.FolderPath:
                    return CreatePathEditor(field);
                default:
                    return new TextBox
                    {
                        Dock = DockStyle.Fill,
                        Height = field.Editor == ToolSettingEditor.MultilineText ? 88 : 28,
                        Multiline = field.Editor == ToolSettingEditor.MultilineText,
                        AcceptsReturn = field.Editor == ToolSettingEditor.MultilineText,
                        ScrollBars = field.Editor == ToolSettingEditor.MultilineText ? ScrollBars.Vertical : ScrollBars.None,
                        UseSystemPasswordChar = field.Editor == ToolSettingEditor.Password,
                        Margin = new Padding(4),
                        Text = GetValue(field)?.Value<string>()?.ToWinFormat() ?? string.Empty
                    };
            }
        }

        private Control CreatePathEditor(ToolSettingDefinition field)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 36,
                Margin = new Padding(0)
            };
            var textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = GetValue(field)?.Value<string>() ?? string.Empty,
                Margin = new Padding(4)
            };
            var browse = new Button
            {
                Dock = DockStyle.Right,
                Width = 88,
                Text = "Browse...",
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(4)
            };
            browse.Click += (_, _) =>
            {
                if (field.Editor == ToolSettingEditor.FolderPath)
                {
                    using var dialog = new FolderBrowserDialog
                    {
                        Description = $"Select {field.DisplayName}",
                        UseDescriptionForTitle = true,
                        SelectedPath = Directory.Exists(textBox.Text) ? textBox.Text : string.Empty
                    };
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                        textBox.Text = dialog.SelectedPath;
                }
                else
                {
                    using var dialog = new OpenFileDialog
                    {
                        Title = $"Select {field.DisplayName}",
                        CheckFileExists = true,
                        Filter = "All files|*.*",
                        FileName = File.Exists(textBox.Text) ? textBox.Text : string.Empty
                    };
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                        textBox.Text = dialog.FileName;
                }
            };
            panel.Controls.Add(textBox);
            panel.Controls.Add(browse);
            return panel;
        }

        private JToken? GetValue(ToolSettingDefinition field) =>
            _initialValues.TryGetValue(field.Key, out var value) && value is not null
                ? value
                : field.DefaultValue;

        private decimal GetNumericValue(ToolSettingDefinition field)
        {
            try
            {
                var value = GetValue(field)?.Value<decimal>() ?? 0;
                return Math.Clamp(value, field.Minimum ?? decimal.MinValue, field.Maximum ?? decimal.MaxValue);
            }
            catch
            {
                return field.Minimum ?? 0;
            }
        }

        private JObject CollectValues()
        {
            var values = new JObject();
            foreach (var field in _schema)
            {
                if (!_editors.TryGetValue(field.Key, out var editor))
                    continue;
                switch (field.Editor)
                {
                    case ToolSettingEditor.Boolean:
                        values[field.Key] = new JValue(((ModernCheckBox)editor).Checked);
                        break;
                    case ToolSettingEditor.Integer:
                        values[field.Key] = new JValue(decimal.ToInt64(((ModernNumericUpDown)editor).Value));
                        break;
                    case ToolSettingEditor.Number:
                        values[field.Key] = new JValue(((ModernNumericUpDown)editor).Value);
                        break;
                    case ToolSettingEditor.Choice:
                        var index = ((ModernComboBox)editor).SelectedIndex;
                        values[field.Key] = index >= 0 && index < field.Choices.Count
                            ? new JValue(field.Choices[index].Value)
                            : JValue.CreateNull();
                        break;
                    case ToolSettingEditor.FilePath:
                    case ToolSettingEditor.FolderPath:
                        values[field.Key] = new JValue(editor.Controls.OfType<TextBox>().First().Text);
                        break;
                    default:
                        values[field.Key] = new JValue(((TextBox)editor).Text.ToLinuxFormat());
                        break;
                }
            }
            return values;
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            var values = CollectValues();
            var validation = ToolSettingsValidation.Validate(_schema, values);
            if (!validation.IsSuccess)
            {
                ShowError(validation);
                return;
            }

            var result = _provider.Apply(values);
            if (!result.IsSuccess)
            {
                ShowError(result);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowError(ToolSettingsResult result)
        {
            _errorLabel.Text = result.ErrorMessage ?? "The settings could not be saved.";
            _errorLabel.Visible = true;
            if (result.SettingKey is not null && _editors.TryGetValue(result.SettingKey, out var editor))
            {
                var focusTarget = editor is Panel ? editor.Controls.OfType<TextBox>().FirstOrDefault() ?? editor : editor;
                focusTarget.Focus();
            }
        }
    }
}
