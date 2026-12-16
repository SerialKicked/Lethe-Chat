using LetheAISharp;
using LetheAISharp.Agent;
using LetheAISharp.Files;
using LetheAISharp.LLM;
using LetheAISharp.Memory;
using LetheAISharp.Moods;
using LetheChat.Files;
using LetheChat.Plugins;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LetheChat.Controls.ModernCheckedListBox;

namespace LetheChat.Forms
{
    public partial class CharEditForm : Form
    {
        private Character SelectedCharacter = new();
        private readonly ToolTip _toolTip = new() { AutoPopDelay = 12000, InitialDelay = 400, ReshowDelay = 200 };
        private readonly Dictionary<string, string> _taskDescriptions = new(StringComparer.Ordinal);

        public CharEditForm()
        {
            InitializeComponent();
            KeyPreview = true;
            SetupTooltips();
            listAgentTasks.HoveredIndexChanged += listAgentTasks_HoveredIndexChanged;
        }

        private static string Desc<T>(string propertyName) =>
            typeof(T).GetProperty(propertyName)
                     ?.GetCustomAttribute<DescriptionAttribute>()
                     ?.Description ?? string.Empty;

        private void SetupTooltips()
        {
            // General tab
            _toolTip.SetToolTip(ed_name,          Desc<BasePersona>(nameof(BasePersona.Name)));
            _toolTip.SetToolTip(ck_isuser,         Desc<BasePersona>(nameof(BasePersona.IsUser)));
            _toolTip.SetToolTip(ed_bio,            Desc<BasePersona>(nameof(BasePersona.Bio)));
            _toolTip.SetToolTip(edMiniBio,         Desc<Character>(nameof(Character.MiniBio)));
            _toolTip.SetToolTip(ckNoGuidance,      Desc<BasePersona>(nameof(BasePersona.DisableBotGuidance)));
            _toolTip.SetToolTip(ed_scenario,       Desc<BasePersona>(nameof(BasePersona.Scenario)));
            _toolTip.SetToolTip(ed_firstmessage,   Desc<BasePersona>(nameof(BasePersona.FirstMessage)));
            _toolTip.SetToolTip(cb_icon,           Desc<Character>(nameof(Character.Icon)));
            _toolTip.SetToolTip(ed_outetts,        Desc<Character>(nameof(Character.TTSVoice)));

            // Style tab
            _toolTip.SetToolTip(ed_writingstyle,   Desc<BasePersona>(nameof(BasePersona.ExampleDialogs)));
            _toolTip.SetToolTip(ckl_worldinfo,     Desc<BasePersona>(nameof(BasePersona.Worlds)));

            // System Prompt tab
            _toolTip.SetToolTip(ed_sysprompt,      Desc<BasePersona>(nameof(BasePersona.SystemPrompt)));

            // Agent tab
            _toolTip.SetToolTip(ckAgent,           Desc<BasePersona>(nameof(BasePersona.AgentMode)));
            listAgentTasks.SetToolTipText(_toolTip, Desc<BasePersona>(nameof(BasePersona.AgentTasks)));
            _toolTip.SetToolTip(btTaskSettings,    "Edit stored settings for the selected background task on this character. Available even when the task is disabled.");
            _toolTip.SetToolTip(ckAllowEurekas,    Desc<Brain>(nameof(Brain.DisableEurekas)));
            _toolTip.SetToolTip(numEurekaMinMess,  Desc<Brain>(nameof(Brain.MinMessageDelay)));
            _toolTip.SetToolTip(numEurekaMinTime,  Desc<Brain>(nameof(Brain.MinInsertDelay)));
            _toolTip.SetToolTip(numKeepEurekas,    Desc<Brain>(nameof(Brain.EurekaCutOff)));
            _toolTip.SetToolTip(ckToolOverride,    Desc<BasePersona>(nameof(BasePersona.OverrideDefaultToolset)));
            _toolTip.SetToolTip(listTools,         Desc<BasePersona>(nameof(BasePersona.Tools)));

            // Settings tab
            _toolTip.SetToolTip(ck_caninitchat,    Desc<Character>(nameof(Character.CanInitiateChat)));
            _toolTip.SetToolTip(ckMoodSystem,      Desc<Brain>(nameof(Brain.MoodHandling)));
            _toolTip.SetToolTip(ck_senseoftime,    Desc<BasePersona>(nameof(BasePersona.SenseOfTime)));
            _toolTip.SetToolTip(ck_irldates,       Desc<BasePersona>(nameof(BasePersona.DatesInSessionSummaries)));
            _toolTip.SetToolTip(ckPassword,        Desc<Character>(nameof(Character.Protected)));
            _toolTip.SetToolTip(cb_pointsystems,   Desc<Character>(nameof(Character.PointSystem)));
            _toolTip.SetToolTip(num_ptvalue,       Desc<Character>(nameof(Character.PointValue)));
            _toolTip.SetToolTip(num_minAFK,        Desc<Brain>(nameof(Brain.HoursBeforeAFK)));
            _toolTip.SetToolTip(num_selfedittokens,Desc<BasePersona>(nameof(BasePersona.SelfEditTokens)));
            _toolTip.SetToolTip(ed_selfedit,       Desc<BasePersona>(nameof(BasePersona.SelfEditField)));

            // Timer Plugin
            _toolTip.SetToolTip(ckTimerEnable,     Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.Enabled)));
            _toolTip.SetToolTip(edTimerOn,         Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.StatusLockedMessage)));
            _toolTip.SetToolTip(edTimerOff,        Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.StatusUnlockedMessage)));
            _toolTip.SetToolTip(edTimerExpired,    Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.StatusLockOverMessage)));
            _toolTip.SetToolTip(ckTimerActive,     Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.IsLocked)));
            _toolTip.SetToolTip(ckTimerAutoExpire, Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.AutomaticUnlockOnDurationEnd)));
            _toolTip.SetToolTip(ckTimerAddDuration,Desc<ToggleMonitorSettings>(nameof(ToggleMonitorSettings.ShowLockDuration)));

            // Mood tab
            _toolTip.SetToolTip(ckStaticMood,      Desc<Brain>(nameof(Brain.StaticMood)));

            _toolTip.IsBalloon = true;
            _toolTip.ToolTipIcon = ToolTipIcon.Info;
            _toolTip.ToolTipTitle = "Help";
        }

        public void SetupCharacterEditor(string Forceid = "", bool addEvents = true)
        {
            cb_charlist.Items.Clear();
            foreach (var item in DataFiles.Characters)
            {
                cb_charlist.Items.Add(item.Value.UniqueName);
            }
            cb_pointsystems.Items.Clear();
            foreach (var item in DataFiles.Points)
            {
                cb_pointsystems.Items.Add(item.Key);
            }

            var idwant = 0;
            if (Forceid != "")
                idwant = cb_charlist.Items.IndexOf(Forceid);
            if (idwant < 0)
                idwant = 0;
            if (cb_charlist.Items.Count > 0)
            {
                cb_charlist.SelectedIndex = idwant;
                SelectedCharacter = DataFiles.Characters[cb_charlist.SelectedItem!.ToString()!].Copy<Character>()!;
            }
            if (addEvents)
            {
                cb_charlist.SelectedIndexChanged += (sender, e) =>
                {
                    SelectedCharacter = DataFiles.Characters[cb_charlist.SelectedItem!.ToString()!].Copy<Character>()!;
                    LoadCharacterSettings(SelectedCharacter);
                };

                cb_icon.Items.Clear();
                // load all the png and jpg files in the data/img folder
                var files = Directory.GetFiles("data/img", "*.png");
                files = [.. files, .. Directory.GetFiles("data/img", "*.jpg")];
                foreach (var item in files)
                {
                    cb_icon.Items.Add(Path.GetFileName(item));
                }
            }
            LoadCharacterSettings(SelectedCharacter);
        }

        private Character SaveUIToCharacter()
        {
            var mychar = SelectedCharacter.Copy<Character>()!;
            mychar.Name = ed_name.Text;
            mychar.Bio = ed_bio.Text.ToLinuxFormat();
            mychar.Scenario = ed_scenario.Text.ToLinuxFormat();
            mychar.FirstMessage = [.. ed_firstmessage.Lines];
            mychar.IsUser = ck_isuser.Checked;
            mychar.SystemPrompt = ed_sysprompt.Text.ToLinuxFormat();
            mychar.TTSVoice = ed_outetts.Text;
            mychar.ExampleDialogs = [.. ed_writingstyle.Lines];
            mychar.CanInitiateChat = ck_caninitchat.Checked;
            mychar.SenseOfTime = ck_senseoftime.Checked;
            mychar.SelfEditTokens = (int)num_selfedittokens.Value;
            mychar.SelfEditField = ed_selfedit.Text.ToLinuxFormat();
            mychar.Icon = cb_icon.SelectedText ?? string.Empty;
            mychar.Worlds = [.. ckl_worldinfo.CheckedItems.Cast<string>()];
            mychar.PointSystem = (cb_pointsystems.SelectedIndex != -1) ? cb_pointsystems.Text : string.Empty;
            mychar.PointValue = (int)num_ptvalue.Value;
            mychar.DatesInSessionSummaries = ck_irldates.Checked;
            mychar.Protected = ckPassword.Checked;
            mychar.UniqueName = edFilename.Text;
            mychar.Brain.MoodHandling = ckMoodSystem.Checked;
            mychar.Brain.DisableEurekas = !ckAllowEurekas.Checked;
            mychar.Brain.HoursBeforeAFK = (float)num_minAFK.Value;
            mychar.Brain.MinMessageDelay = (int)numEurekaMinMess.Value;
            mychar.Brain.MinInsertDelay = TimeSpan.FromHours((double)numEurekaMinTime.Value);
            mychar.Brain.EurekaCutOff = TimeSpan.FromDays((int)numKeepEurekas.Value);
            mychar.Brain.StaticMood = ckStaticMood.Checked;
            mychar.Brain.Mood.MoodData = ReadMoodGridData();
            mychar.AgentMode = ckAgent.Checked;
            mychar.AgentTasks = [.. listAgentTasks.CheckedItems.Cast<string>()];
            mychar.DisableBotGuidance = ckNoGuidance.Checked;
            mychar.MiniBio = edMiniBio.Text.ToLinuxFormat();
            mychar.LockSettings.Enabled = ckTimerEnable.Checked;
            mychar.LockSettings.StatusUnlockedMessage = edTimerOff.Text.ToLinuxFormat();
            mychar.LockSettings.StatusLockedMessage = edTimerOn.Text.ToLinuxFormat();
            mychar.LockSettings.StatusLockOverMessage = edTimerExpired.Text.ToLinuxFormat();
            mychar.LockSettings.IsLocked = ckTimerActive.Checked;
            mychar.LockSettings.AutomaticUnlockOnDurationEnd = ckTimerAutoExpire.Checked;
            mychar.LockSettings.ShowLockDuration = ckTimerAddDuration.Checked;
            mychar.Brain.DailySchedulePrefix = edSchedulePrefix.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Sunday] = edSunday.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Monday] = edMonday.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Tuesday] = edTuesday.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Wednesday] = edWednesday.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Thursday] = edThursday.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Friday] = edFriday.Text;
            mychar.Brain.DailySchedule[(int)DayOfWeek.Saturday] = edSaturday.Text;
            mychar.OverrideDefaultToolset = ckToolOverride.Checked;
            mychar.Tools = [.. listTools.CheckedItems.Cast<string>()];

            return mychar;
        }

        private void LoadCharacterSettings(Character selectedCharacter)
        {
            ed_name.Text = selectedCharacter.Name;
            ed_bio.Text = selectedCharacter.Bio.ToWinFormat();
            ed_scenario.Text = selectedCharacter.Scenario.ToWinFormat();
            ed_firstmessage.Clear();
            ed_firstmessage.Lines = [.. selectedCharacter.FirstMessage];
            ck_isuser.Checked = selectedCharacter.IsUser;
            ed_sysprompt.Text = selectedCharacter.SystemPrompt.ToWinFormat();
            ed_outetts.Text = selectedCharacter.TTSVoice;
            ed_writingstyle.Clear();
            ed_writingstyle.Lines = [.. selectedCharacter.ExampleDialogs];
            ck_caninitchat.Checked = selectedCharacter.CanInitiateChat;
            ck_senseoftime.Checked = selectedCharacter.SenseOfTime;
            num_selfedittokens.Value = selectedCharacter.SelfEditTokens;
            ed_selfedit.Text = selectedCharacter.SelfEditField.ToWinFormat();
            num_ptvalue.Value = selectedCharacter.PointValue;
            ck_irldates.Checked = selectedCharacter.DatesInSessionSummaries;
            ckPassword.Checked = selectedCharacter.Protected;
            ckMoodSystem.Checked = selectedCharacter.Brain.MoodHandling;
            ckAllowEurekas.Checked = !selectedCharacter.Brain.DisableEurekas;
            num_minAFK.Value = (decimal)selectedCharacter.Brain.HoursBeforeAFK;
            numEurekaMinMess.Value = selectedCharacter.Brain.MinMessageDelay;
            numEurekaMinTime.Value = (decimal)selectedCharacter.Brain.MinInsertDelay.TotalHours;
            numKeepEurekas.Value = (decimal)selectedCharacter.Brain.EurekaCutOff.TotalDays;
            ckAgent.Checked = selectedCharacter.AgentMode;
            ckNoGuidance.Checked = selectedCharacter.DisableBotGuidance;
            edMiniBio.Text = selectedCharacter.MiniBio.ToWinFormat();
            edTimerExpired.Text = selectedCharacter.LockSettings.StatusLockOverMessage.ToWinFormat();
            edTimerOff.Text = selectedCharacter.LockSettings.StatusUnlockedMessage.ToWinFormat();
            edTimerOn.Text = selectedCharacter.LockSettings.StatusLockedMessage.ToWinFormat();
            ckTimerActive.Checked = selectedCharacter.LockSettings.IsLocked;
            ckTimerAutoExpire.Checked = selectedCharacter.LockSettings.AutomaticUnlockOnDurationEnd;
            ckTimerEnable.Checked = selectedCharacter.LockSettings.Enabled;
            ckTimerAddDuration.Checked = selectedCharacter.LockSettings.ShowLockDuration;
            ckStaticMood.Checked = selectedCharacter.Brain.StaticMood;

            //tools
            listTools.Items.Clear();
            var avail = LLMEngine.ToolManager.GetRegisteredToolListIds();
            foreach (var toolset in avail)
            {
                listTools.Items.Add(toolset, selectedCharacter.Tools.Contains(toolset));
            }
            ckToolOverride.Checked = selectedCharacter.OverrideDefaultToolset;


            edFilename.Text = selectedCharacter.UniqueName;
            
            ckl_worldinfo.Items.Clear();
            foreach (var item in DataFiles.WorldInfos)
            {
                ckl_worldinfo.Items.Add(item.Value.UniqueName, selectedCharacter.Worlds.Contains(item.Value.UniqueName));
            }

            listAgentTasks.Items.Clear();
            _taskDescriptions.Clear();
            btTaskSettings.Enabled = false;
            var tasks = AgentRuntime.GetRegisteredPluginIds();
            foreach (var item in tasks)
            {
                listAgentTasks.Items.Add(item, selectedCharacter.AgentTasks.Contains(item));
                var desc = AgentRuntime.GetRegisteredPlugin(item)?.Description;
                if (!string.IsNullOrWhiteSpace(desc))
                    _taskDescriptions[item] = desc;
            }

            // set cb_icon item index to the one that matches the selected character icon
            cb_icon.SelectedIndex = cb_icon.Items.IndexOf(selectedCharacter.Icon);

            cb_pointsystems.SelectedIndex = !string.IsNullOrWhiteSpace(selectedCharacter.PointSystem) && DataFiles.Points.ContainsKey(selectedCharacter.PointSystem) ? cb_pointsystems.Items.IndexOf(selectedCharacter.PointSystem) : -1;

            edSchedulePrefix.Text = selectedCharacter.Brain.DailySchedulePrefix;
            edSunday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Sunday] ?? string.Empty;
            edMonday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Monday] ?? string.Empty;
            edTuesday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Tuesday] ?? string.Empty;
            edWednesday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Wednesday] ?? string.Empty;
            edThursday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Thursday] ?? string.Empty;
            edFriday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Friday] ?? string.Empty;
            edSaturday.Text = selectedCharacter.Brain.DailySchedule[(int)DayOfWeek.Saturday] ?? string.Empty;

            PopulateMoodGrid(selectedCharacter);
        }

        private void PopulateMoodGrid(Character character)
        {
            dgvMoods.Columns.Clear();
            dgvMoods.Rows.Clear();

            dgvMoods.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colEnabled",
                HeaderText = "Enabled",
                Width = 60,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            });
            dgvMoods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colName",
                HeaderText = "Mood",
                ReadOnly = true,
                FillWeight = 40,
            });
            dgvMoods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDescription",
                HeaderText = "Description",
                ReadOnly = true,
                FillWeight = 60,
            });
            dgvMoods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colValue",
                HeaderText = "Value",
                Width = 100,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            });

            var moodData = character.Brain.Mood.MoodData;

            foreach (var kvp in MoodManager.Moodlets)
            {
                bool enabled = moodData.ContainsKey(kvp.Key);
                double value = enabled ? moodData[kvp.Key] : kvp.Value.StartingValue;
                dgvMoods.Rows.Add(enabled, kvp.Key, kvp.Value.Description, value.ToString("F5"));
            }

            // Apply dark theme styling
            dgvMoods.EnableHeadersVisualStyles = false;
            dgvMoods.DefaultCellStyle.BackColor = Color.FromArgb(37, 37, 37);
            dgvMoods.DefaultCellStyle.ForeColor = Color.FromArgb(230, 230, 230);
            dgvMoods.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 60);
            dgvMoods.DefaultCellStyle.SelectionForeColor = Color.FromArgb(230, 230, 230);
            dgvMoods.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvMoods.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(230, 230, 230);
        }

        private Dictionary<string, double> ReadMoodGridData()
        {
            var data = new Dictionary<string, double>();
            foreach (DataGridViewRow row in dgvMoods.Rows)
            {
                if (row.IsNewRow) continue;
                bool enabled = row.Cells["colEnabled"].Value is true;
                if (!enabled) continue;

                string name = row.Cells["colName"].Value?.ToString() ?? string.Empty;
                string valStr = row.Cells["colValue"].Value?.ToString() ?? "0";
                if (double.TryParse(valStr, out double val))
                    data[name] = val;
            }
            return data;
        }

        private void bt_worldsave_Click(object sender, EventArgs e)
        {
            var NewName = edFilename.Text;
            if (string.IsNullOrWhiteSpace(NewName))
            {
                MessageBox.Show("Please select a valide name for the character");
                return;
            }
            // If name already exists ask for confirmation
            if (DataFiles.Characters.ContainsKey(NewName) && (MessageBox.Show("This character already exists, do you want to overwrite it?", "Overwrite?", MessageBoxButtons.YesNo) == DialogResult.No))
                return;
            SelectedCharacter = SaveUIToCharacter();
            SelectedCharacter.UniqueName = NewName;
            DataFiles.Characters[NewName] = SelectedCharacter;
            (SelectedCharacter as IFile).SaveToFile("data/chars/" + NewName + ".json");

            SetupCharacterEditor(NewName, false);

            LLMEngine.LoadPersonas([.. DataFiles.Characters.Values]);
            // Update the sampler list in the chat menu
            var currselection = cb_charlist.SelectedItem?.ToString() ?? string.Empty;
            cb_charlist.Items.Clear();
            foreach (var item in DataFiles.Characters)
            {
                cb_charlist.Items.Add(item.Value.UniqueName);
            }
            var newidx = cb_charlist.Items.IndexOf(currselection);
            cb_charlist.SelectedIndex = newidx == -1 ? 0 : newidx;

        }

        private void cb_icon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // load the image from the data/img folder into the picture
            if (!File.Exists("data/img/" + cb_icon.SelectedText))
                return;
            var img = Image.FromFile("data/img/" + cb_icon.SelectedText);
            if (img != null)
            {
                pic.Image = img;
            }
        }

        private async void btRegenBio_Click(object sender, EventArgs e)
        {
            if (SelectedCharacter == null)
                return;
            SelectedCharacter.LoadChatHistory();
            if (SelectedCharacter.History.Sessions.Count < 2)
                return;
            if (num_selfedittokens.Value == 0)
            {
                ed_selfedit.Text = string.Empty;
                SelectedCharacter.SelfEditField = string.Empty;
                SelectedCharacter.SelfEditTokens = 0;
            }
            else
            {
                SelectedCharacter.SelfEditTokens = (int)num_selfedittokens.Value;
                await SelectedCharacter.UpdateSelfEditSection();
                ed_selfedit.Text = SelectedCharacter.SelfEditField.ToWinFormat();
            }
        }

        private void ckPassword_CheckedChanged(object sender, EventArgs e)
        {
            SelectedCharacter.Protected = ckPassword.Checked;
        }

        private void listAgentTasks_HoveredIndexChanged(object? sender, int index)
        {
            if (index >= 0 && index < listAgentTasks.Items.Count)
            {
                var taskId = listAgentTasks.Items[index].Item?.ToString();
                if (!string.IsNullOrWhiteSpace(taskId) && _taskDescriptions.TryGetValue(taskId, out var desc))
                {
                    listAgentTasks.SetToolTipText(_toolTip, $"{taskId}{Environment.NewLine}{desc}");
                    return;
                }
            }
            listAgentTasks.SetToolTipText(_toolTip, Desc<BasePersona>(nameof(BasePersona.AgentTasks)));
        }

        private void listAgentTasks_SelectedIndexChanged(object? sender, EventArgs e)
        {
            btTaskSettings.Enabled = listAgentTasks.SelectedItem is string taskId && !string.IsNullOrWhiteSpace(taskId);
        }

        private void btTaskSettings_Click(object? sender, EventArgs e)
        {
            var taskId = listAgentTasks.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(taskId))
                return;

            var uniqueName = !string.IsNullOrWhiteSpace(SelectedCharacter.UniqueName)
                ? SelectedCharacter.UniqueName
                : edFilename.Text.Trim();
            if (string.IsNullOrWhiteSpace(uniqueName))
            {
                MessageBox.Show(this, "Please set a filename for this character before configuring task settings.", "Task Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var displayName = !string.IsNullOrWhiteSpace(SelectedCharacter.Name)
                ? SelectedCharacter.Name
                : uniqueName;

            try
            {
                using var editor = new AgentTaskSettingsForm(uniqueName, displayName, taskId);
                editor.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to open task settings: {ex.Message}", "Task Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CharEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }
    }
}
