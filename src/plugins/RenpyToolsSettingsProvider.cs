using System;
using System.Collections.Generic;
using System.IO;
using LetheAISharp.Agent.Tools;
using LetheAISharp.LLM;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace LetheChat.Plugins
{
    /// <summary>
    /// Owns the Ren'Py Tools JSON configuration (<c>RenpyTools.json</c>), validates the configured
    /// Ren'Py game folder, and automatically installs/updates <c>lethe_renpy_bridge.rpy</c> when enabled.
    /// </summary>
    internal sealed class RenpyToolsSettingsProvider : JsonToolSettingsProvider
    {
        public const string DefaultSystemInstruction =
            "You have access to [RenPy] tools to play a Ren'Py visual novel together with the user. " +
            "Call RenpyReadScreen to see the latest dialogue, active choices, and (when vision is enabled) a screenshot of the game. " +
            "Pay attention to the distinction between Selectable Choices (numbered 1..N) and Disabled / Greyed-Out Choices: " +
            "greyed-out choices are shown for narrative context only and cannot be selected. " +
            "Play cooperatively with the user: react to the story, discuss options together, and wait for the user's input before calling RenpySelectChoice or RenpyAdvance unless they ask you to pick or advance. " +
            "Do not chain multiple choices in a single turn unless the user explicitly asks you to play ahead on your own.";

        private static readonly IReadOnlyList<ToolSettingDefinition> Schema =
        [
            new()
            {
                Key = nameof(SystemInstruction),
                DisplayName = "System instruction",
                Description = "Guidance injected into the system prompt when the Ren'Py toolset is active.",
                Editor = ToolSettingEditor.MultilineText,
                DefaultValue = new JValue(DefaultSystemInstruction)
            },
            new()
            {
                Key = nameof(GameFolder),
                DisplayName = "Ren'Py game folder",
                Description = "Root folder of the Ren'Py game (the folder containing the 'game' subfolder, e.g. H:\\Games\\Slay the Princess). Leave empty to auto-connect only by localhost port.",
                Editor = ToolSettingEditor.FolderPath,
                DefaultValue = new JValue(string.Empty),
                MustExist = true
            },
            new()
            {
                Key = nameof(AutoInstallBridge),
                DisplayName = "Auto-install / update bridge script",
                Description = "Automatically copies or updates 'lethe_renpy_bridge.rpy' inside the game's 'game/' subfolder when saving settings.",
                Editor = ToolSettingEditor.Boolean,
                DefaultValue = new JValue(true)
            },
            new()
            {
                Key = nameof(EnableScreenshots),
                DisplayName = "Capture screenshots (vision)",
                Description = "Attach a screenshot of the game to RenpyReadScreen when a vision-capable model is loaded. Uses the global Image Resolution setting.",
                Editor = ToolSettingEditor.Boolean,
                DefaultValue = new JValue(true)
            },
            new()
            {
                Key = nameof(ConfirmChoiceSelection),
                DisplayName = "Confirm before selecting choices",
                Description = "Ask for manual confirmation before the bot clicks a choice in the game.",
                Editor = ToolSettingEditor.Boolean,
                DefaultValue = new JValue(false)
            },
            new()
            {
                Key = nameof(AllowAdvanceDialogue),
                DisplayName = "Allow bot to advance dialogue",
                Description = "Allow the bot to use RenpyAdvance to click through dialogue lines. Disable if you always want to advance dialogue manually in-game.",
                Editor = ToolSettingEditor.Boolean,
                DefaultValue = new JValue(true)
            },
            new()
            {
                Key = nameof(BridgePort),
                DisplayName = "Bridge port",
                Description = "Preferred localhost TCP port used by the Ren'Py bridge script.",
                Editor = ToolSettingEditor.Integer,
                DefaultValue = new JValue(RenpyBridgeClient.DefaultBridgePort),
                Minimum = 1024,
                Maximum = 65535
            },
            new()
            {
                Key = nameof(ActionDelayMs),
                DisplayName = "Post-action settle delay (ms)",
                Description = "Time in milliseconds to wait after selecting a choice or advancing dialogue before reading back the next state.",
                Editor = ToolSettingEditor.Integer,
                DefaultValue = new JValue(500),
                Minimum = 100,
                Maximum = 5000
            }
        ];

        public RenpyToolsSettingsProvider()
            : base(Path.Combine(AppContext.BaseDirectory, "RenpyTools.json"))
        {
        }

        public override string DisplayName => "Ren'Py Tools";

        public string SystemInstruction { get; private set; } = DefaultSystemInstruction;

        public string GameFolder { get; private set; } = string.Empty;

        public bool AutoInstallBridge { get; private set; } = true;

        public bool EnableScreenshots { get; private set; } = true;

        public bool ConfirmChoiceSelection { get; private set; }

        public bool AllowAdvanceDialogue { get; private set; } = true;

        public int BridgePort { get; private set; } = RenpyBridgeClient.DefaultBridgePort;

        public int ActionDelayMs { get; private set; } = 500;

        public override IReadOnlyList<ToolSettingDefinition> GetSchema() => Schema;

        protected override ToolSettingsResult ValidateValues(JObject values)
        {
            var baseResult = base.ValidateValues(values);
            if (!baseResult.IsSuccess)
                return baseResult;

            var folder = values.Value<string>(nameof(GameFolder)) ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(folder))
            {
                if (!RenpyBridgeClient.ValidateGameFolder(folder, out var normalized, out var error))
                    return ToolSettingsResult.Failure(error, nameof(GameFolder));
                values[nameof(GameFolder)] = new JValue(normalized);
            }
            return ToolSettingsResult.Success();
        }

        public override ToolSettingsResult Apply(JObject values)
        {
            var result = base.Apply(values);
            if (!result.IsSuccess)
                return result;

            if (AutoInstallBridge && !string.IsNullOrWhiteSpace(GameFolder))
            {
                if (!RenpyBridgeClient.TryInstallBridge(GameFolder, BridgePort, out var msg))
                    return ToolSettingsResult.Failure(msg, nameof(GameFolder));
                LLMEngine.Logger?.LogInformation("[RenPy] {Message}", msg);
            }

            return ToolSettingsResult.Success();
        }

        protected override void ApplyToRuntime(JObject values)
        {
            var instr = values.Value<string>(nameof(SystemInstruction));
            SystemInstruction = string.IsNullOrWhiteSpace(instr) ? DefaultSystemInstruction : instr;
            GameFolder = RenpyBridgeClient.NormalizeGameFolder(values.Value<string>(nameof(GameFolder)));
            AutoInstallBridge = values.Value<bool?>(nameof(AutoInstallBridge)) ?? true;
            EnableScreenshots = values.Value<bool?>(nameof(EnableScreenshots)) ?? true;
            ConfirmChoiceSelection = values.Value<bool?>(nameof(ConfirmChoiceSelection)) ?? false;
            AllowAdvanceDialogue = values.Value<bool?>(nameof(AllowAdvanceDialogue)) ?? true;
            BridgePort = Math.Clamp(values.Value<int?>(nameof(BridgePort)) ?? RenpyBridgeClient.DefaultBridgePort, 1024, 65535);
            ActionDelayMs = Math.Clamp(values.Value<int?>(nameof(ActionDelayMs)) ?? 500, 100, 5000);
        }
    }
}
