using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LetheAISharp;
using LetheAISharp.Agent.Tools;
using LetheAISharp.LLM;
using Microsoft.Extensions.Logging;
using OpenAI;

namespace LetheChat.Plugins
{
    /// <summary>
    /// Configurable function-calling toolset for co-op play of Ren'Py visual novels.
    /// Communicates with <c>mods/renpy_bridge.rpy</c> over localhost HTTP to read dialogue
    /// deltas, inspect selectable and greyed-out choices, capture native Ren'Py screenshots
    /// when a vision-capable model is active, select choices, and advance dialogue.
    /// </summary>
    internal sealed class RenpyTools : IToolList, IConfigurableToolList
    {
        private static readonly RenpyToolsSettingsProvider ToolSettings = new();
        private readonly RenpyBridgeClient _client = new();
        private readonly List<Tool> _toolList = [];

        public RenpyTools()
        {
            try
            {
                ToolSettings.Load();
            }
            catch (Exception ex)
            {
                LLMEngine.Logger?.LogError(ex, "Failed to load RenpyTools.json. Ren'Py Tools will use its defaults until the file is fixed.");
            }
        }

        public IToolSettingsProvider Settings => ToolSettings;

        public string Id => "RenPy";

        public string Description =>
            "Play Ren'Py visual novels together with the user: read dialogue and choices (including greyed-out options), " +
            "view game screenshots when vision is enabled, select choices, and advance dialogue.";

        public string SystemPromptInstruction => ToolSettings.SystemInstruction;

        public IReadOnlyList<Tool> GetToolList() => _toolList;

        public bool RequiresConfirmation(string functionName)
        {
            return ToolSettings.ConfirmChoiceSelection
                && functionName.StartsWith(nameof(RenpySelectChoice), StringComparison.OrdinalIgnoreCase);
        }

        public void LoadTools(bool clearExisting = false)
        {
            _toolList.Clear();
            if (clearExisting)
                Tool.ClearRegisteredTools();

            _toolList.Add(Tool.GetOrCreateTool(
                this,
                nameof(RenpyReadScreen),
                "[RenPy] Reads the current state of the running Ren'Py game: active screen mode, all new dialogue since the last check, selectable choices (numbered 1..N), disabled/greyed-out choices (unselectable), and a screenshot of the game when vision is enabled."));

            _toolList.Add(Tool.GetOrCreateTool(
                this,
                nameof(RenpySelectChoice),
                "[RenPy] Selects one of the currently visible Selectable Choices. Always pass both choiceNumber (1-based number from the LATEST menu list — numbers shift whenever earlier choices disappear) and expectedText (a snippet of the option text you intend to pick) to prevent picking the wrong option. Disabled/greyed-out choices cannot be selected. Automatically includes a screenshot if the result is another choice menu (when vision is enabled). Only call this after discussing with the user or when the user asks you to choose."));

            _toolList.Add(Tool.GetOrCreateTool(
                this,
                nameof(RenpyAdvance),
                "[RenPy] Advances dialogue in the Ren'Py game by one or more lines (stops automatically if a choice menu appears or the game is not on a dialogue screen). Automatically includes a screenshot when a choice menu is reached (when vision is enabled). Only call this when the user wants you to advance dialogue."));

            _toolList.Add(Tool.GetOrCreateTool(
                this,
                nameof(RenpyGetHistory),
                "[RenPy] Retrieves recent dialogue lines from the Ren'Py game's history log. Useful when joining an ongoing save mid-scene or recalling earlier dialogue."));
        }

        public void UnloadTools()
        {
            foreach (var tool in _toolList)
                Tool.TryUnregisterTool(tool);
            _toolList.Clear();
        }

        // ── Tools ────────────────────────────────────────────────────────────

        public async Task<string> RenpyReadScreen(
            [FunctionParameter("Whether to attach a screenshot of the game when vision is available. Defaults to true.")] bool includeScreenshot = true)
        {
            var (state, error) = await _client.GetStateAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, consumeDelta: true).ConfigureAwait(false);
            if (state is null)
                return ToolMediaResult.BuildResult($"Error: {error}", Id, "game");

            var text = FormatGameState(state);
            return includeScreenshot
                ? await BuildResultWithOptionalScreenshotAsync(text, wrapPlainText: true).ConfigureAwait(false)
                : ToolMediaResult.BuildResult(text, Id, "game");
        }

        public async Task<string> RenpySelectChoice(
            [FunctionParameter("The 1-based number of the selectable choice to pick from the LATEST Selectable Choices list.")] int choiceNumber,
            [FunctionParameter("The text (or a distinguishing phrase) of the choice you intend to pick, used to verify the choice number has not shifted.")] string expectedText)
        {
            if (choiceNumber < 1)
                return "Error: choiceNumber must be 1 or greater (matching the latest Selectable Choices list).";

            var (res, error) = await _client.SelectChoiceAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, choiceNumber, expectedText).ConfigureAwait(false);
            if (res is null || !res.Selected)
                return $"Error: {error ?? "Could not select choice."}";

            await Task.Delay(ToolSettings.ActionDelayMs).ConfigureAwait(false);

            var sb = new StringBuilder();
            sb.AppendLinuxLine($"Selected choice {res.Index}: \"{res.Caption}\"");

            var (nextState, _) = await _client.GetStateAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, consumeDelta: true).ConfigureAwait(false);
            if (nextState is not null)
            {
                sb.AppendLinuxLine();
                sb.Append(FormatGameState(nextState));
            }
            sb.AppendLinuxLine();
            sb.AppendLinuxLine("Pause here and let the user react or advance the scene unless they asked you to keep going.");

            var text = sb.ToString().TrimEnd();
            return HasChoices(nextState)
                ? await BuildResultWithOptionalScreenshotAsync(text, wrapPlainText: false).ConfigureAwait(false)
                : text;
        }

        public async Task<string> RenpyAdvance(
            [FunctionParameter("Number of dialogue lines to advance (1 to 10). Stops early if a choice menu appears. Defaults to 1.")] int steps = 1)
        {
            if (!ToolSettings.AllowAdvanceDialogue)
                return "Advancing dialogue by tool is disabled in Ren'Py Tools settings. Ask the user to advance the dialogue in-game.";

            var targetSteps = Math.Clamp(steps, 1, 10);
            var completed = 0;
            string? stopReason = null;

            for (var i = 0; i < targetSteps; i++)
            {
                var (adv, err) = await _client.AdvanceOnceAsync(ToolSettings.GameFolder, ToolSettings.BridgePort).ConfigureAwait(false);
                if (adv is null || !adv.Advanced)
                {
                    stopReason = err ?? "Game is no longer on an advanceable dialogue screen.";
                    break;
                }
                completed++;
                await Task.Delay(ToolSettings.ActionDelayMs).ConfigureAwait(false);

                if (i + 1 < targetSteps)
                {
                    var (peek, _) = await _client.GetStateAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, consumeDelta: false).ConfigureAwait(false);
                    if (peek is null || !string.Equals(peek.Mode, "dialogue", StringComparison.Ordinal))
                    {
                        stopReason = peek is not null
                            ? $"Stopped because the game entered '{peek.Mode}' mode."
                            : "Stopped because the game state could not be read.";
                        break;
                    }
                }
            }

            var (state, stateErr) = await _client.GetStateAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, consumeDelta: true).ConfigureAwait(false);
            if (state is null)
                return completed > 0
                    ? $"Advanced {completed} step(s), but failed to read updated state: {stateErr}"
                    : $"Error: {stopReason ?? stateErr ?? "Could not advance dialogue."}";

            var sb = new StringBuilder();
            if (completed > 0)
                sb.AppendLinuxLine($"Advanced {completed} dialogue step(s)." + (stopReason is not null ? $" ({stopReason})" : string.Empty));
            else if (stopReason is not null)
                sb.AppendLinuxLine($"Did not advance: {stopReason}");

            sb.AppendLinuxLine();
            sb.Append(FormatGameState(state));

            var text = sb.ToString().TrimEnd();
            return HasChoices(state)
                ? await BuildResultWithOptionalScreenshotAsync(text, wrapPlainText: false).ConfigureAwait(false)
                : text;
        }

        private static bool HasChoices(RenpyGameState? state) =>
            state is not null
            && (string.Equals(state.Mode, "choice", StringComparison.Ordinal)
                || state.SelectableChoices.Count > 0
                || state.DisabledChoices.Count > 0);

        private async Task<string> BuildResultWithOptionalScreenshotAsync(string text, bool wrapPlainText)
        {
            if (ToolSettings.EnableScreenshots && LLMEngine.SupportsVision)
            {
                var maxDim = LLMEngine.Settings.ImageResolution;
                var (path, shotErr) = await _client.CaptureScreenshotAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, maxDim).ConfigureAwait(false);
                if (path is not null)
                    return ToolMediaResult.BuildResult(text, Id, "media", path);
                if (!string.IsNullOrWhiteSpace(shotErr))
                    text += $"\n[Screenshot unavailable: {shotErr}]";
            }

            return wrapPlainText
                ? ToolMediaResult.BuildResult(text, Id, "game")
                : text;
        }

        public async Task<string> RenpyGetHistory(
            [FunctionParameter("Number of recent dialogue lines to return (1 to 100). Defaults to 20.")] int count = 20)
        {
            var (history, error) = await _client.GetHistoryAsync(ToolSettings.GameFolder, ToolSettings.BridgePort, count).ConfigureAwait(false);
            if (history is null)
                return $"Error: {error}";

            var sb = new StringBuilder();
            sb.AppendLinuxLine($"**Game:** {history.GameName} (Recent Dialogue History)");
            if (history.Entries.Count == 0)
            {
                sb.AppendLinuxLine("(No dialogue history recorded yet.)");
            }
            else
            {
                foreach (var entry in history.Entries)
                    sb.AppendLinuxLine(FormatDialogueLine(entry));
            }
            return sb.ToString().TrimEnd();
        }

        // ── Formatting helpers ───────────────────────────────────────────────

        private static string FormatGameState(RenpyGameState state)
        {
            var sb = new StringBuilder();
            sb.AppendLinuxLine($"**Game:** {state.GameName}");
            sb.AppendLinuxLine($"**Screen Mode:** {DescribeMode(state)}");

            if (state.TimelineChanged)
            {
                sb.AppendLinuxLine("[Note: Game history changed — the user likely loaded a save or rolled back.]");
                if (state.RecentHistory is { Count: > 0 })
                {
                    sb.AppendLinuxLine();
                    sb.AppendLinuxLine("**Recent Context After Load/Rollback:**");
                    foreach (var line in state.RecentHistory)
                        sb.AppendLinuxLine(FormatDialogueLine(line));
                }
            }

            if (state.Mode == "input" && !string.IsNullOrWhiteSpace(state.InputPrompt))
            {
                sb.AppendLinuxLine();
                sb.AppendLinuxLine($"**Text Input Prompt:** {state.InputPrompt} (The user must type this in-game.)");
            }
            else if (state.Mode == "confirm" && !string.IsNullOrWhiteSpace(state.ConfirmMessage))
            {
                sb.AppendLinuxLine();
                sb.AppendLinuxLine($"**Confirmation Dialog:** {state.ConfirmMessage}");
            }

            if (state.NewDialogue.Count > 0)
            {
                sb.AppendLinuxLine();
                sb.AppendLinuxLine("**New Dialogue:**");
                foreach (var line in state.NewDialogue)
                    sb.AppendLinuxLine(FormatDialogueLine(line));
            }
            else if (state.CurrentDialogue is not null)
            {
                sb.AppendLinuxLine();
                sb.AppendLinuxLine("**Currently Displayed Dialogue (no new lines since last check):**");
                sb.AppendLinuxLine(FormatDialogueLine(state.CurrentDialogue));
            }

            // If current on-screen dialogue differs from the last line of NewDialogue, show it too.
            if (state.NewDialogue.Count > 0 && state.CurrentDialogue is not null)
            {
                var lastNew = state.NewDialogue[^1];
                if (!string.Equals(lastNew.Text, state.CurrentDialogue.Text, StringComparison.Ordinal))
                {
                    sb.AppendLinuxLine();
                    sb.AppendLinuxLine("**Currently Displayed Dialogue:**");
                    sb.AppendLinuxLine(FormatDialogueLine(state.CurrentDialogue));
                }
            }

            if (state.SelectableChoices.Count > 0)
            {
                sb.AppendLinuxLine();
                sb.AppendLinuxLine("**Selectable Choices:**");
                foreach (var choice in state.SelectableChoices)
                    sb.AppendLinuxLine($"{choice.Index}. {choice.Caption}");
            }

            if (state.DisabledChoices.Count > 0)
            {
                sb.AppendLinuxLine();
                sb.AppendLinuxLine("**Disabled / Greyed-Out Choices (cannot be selected):**");
                foreach (var choice in state.DisabledChoices)
                    sb.AppendLinuxLine($"- [DISABLED] {choice.Caption}");
            }

            return sb.ToString().TrimEnd();
        }

        private static string FormatDialogueLine(RenpyDialogueLine line)
        {
            var speaker = string.IsNullOrWhiteSpace(line.Speaker) ? "Narrator" : line.Speaker.Trim();
            return $"{speaker}: {line.Text}";
        }

        private static string DescribeMode(RenpyGameState state) => state.Mode switch
        {
            "choice" => "choice (waiting for a choice selection)",
            "dialogue" => "dialogue (displaying dialogue, waiting to advance)",
            "main_menu" => "main_menu (title screen)",
            "game_menu" => "game_menu (pause/save/load/preferences menu open)",
            "confirm" => "confirm (modal confirmation prompt open)",
            "input" => "input (waiting for typed text input)",
            _ => state.VisibleScreens.Count > 0
                ? $"{state.Mode} (visible screens: {string.Join(", ", state.VisibleScreens.Take(6))})"
                : state.Mode
        };
    }
}
