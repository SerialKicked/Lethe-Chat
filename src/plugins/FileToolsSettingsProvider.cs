using LetheAISharp.Agent.Tools;
using Newtonsoft.Json.Linq;
using System.IO;

namespace LetheChat.Plugins
{
    /// <summary>Owns the File Tools JSON configuration and its one-time migration from settings.json.</summary>
    internal sealed class FileToolsSettingsProvider : JsonToolSettingsProvider
    {
        private static readonly IReadOnlyList<ToolSettingDefinition> Schema =
        [
            new()
            {
                Key = nameof(FileToolsSettings.SystemInstruction),
                DisplayName = "System instruction",
                Description = "The system instruction to use when invoking the LLM with File Tools. This instruction is prepended to the prompt before any user input.",
                Editor = ToolSettingEditor.MultilineText,
                DefaultValue = new JValue("You have access to a [File] management tools operating inside a sandboxed 'workspace' folder on the user's machine. " +
                    "All paths you provide are RELATIVE to that folder; absolute paths are refused. You cannot see the filesystem directly, " +
                    "so orient yourself with ListDirectory (single folder) or GetTree (recursive outline) first, and use Glob " +
                    "(filename patterns, e.g. '**/*.md') or Grep (search file contents by regex) to locate files. " +
                    "ReadFile is line-windowed: if the reply says output was truncated, call it again with a higher startLine to continue. " +
                    "Always ReadFile a file before editing it; ReplaceString matches literal text, so copy the exact characters from the file. " +
                    "WriteFile replaces the WHOLE file; use AppendToFile to add text at the end. DeletePath sends files or folders to the " +
                    "recycle bin; MovePath renames or moves them. OpenWithShell opens a file, folder or program from the workspace for the " +
                    "user with its default application. Hidden, system and link/junction entries are not visible.")
            },
            new()
            {
                Key = "WorkspaceFolder",
                DisplayName = "Workspace folder",
                Description = "Root folder exposed to File Tools. Leave empty to disable filesystem access until a folder is configured.",
                Editor = ToolSettingEditor.FolderPath,
                DefaultValue = new JValue("S:\\"),
                MustExist = true
            },
            Integer("MaxTextFileBytes", "Maximum text file bytes", "Maximum size of a file accepted by text-reading and editing tools.", 2L * 1024 * 1024, 0, long.MaxValue),
            Integer("MaxReadChars", "Maximum read characters", "Maximum characters returned by a single ReadFile call.", 15_000, 1, int.MaxValue),
            Integer("MaxReadLines", "Maximum read lines", "Maximum lines a single ReadFile call may request.", 250, 1, int.MaxValue),
            Integer("MaxListEntries", "Maximum directory entries", "Maximum entries returned by ListDirectory.", 200, 0, int.MaxValue),
            Integer("MaxTreeDepth", "Maximum tree depth", "Maximum depth GetTree and Glob may descend.", 8, 1, int.MaxValue),
            Integer("MaxGlobResults", "Maximum glob results", "Maximum paths returned by Glob.", 100, 0, int.MaxValue),
            Integer("MaxGrepMatches", "Maximum grep matches", "Maximum matches returned by Grep.", 100, 0, int.MaxValue),
            Integer("MaxGrepFiles", "Maximum grep files", "Maximum files Grep will scan before stopping.", 200, 0, int.MaxValue),
            Integer("MaxGrepFileBytes", "Maximum grep file bytes", "Maximum size of a file Grep will scan.", 2L * 1024 * 1024, 0, long.MaxValue),
            Integer("BinarySniffBytes", "Binary sniff bytes", "Number of leading bytes inspected to detect binary files.", 4096, 0, int.MaxValue)
        ];

        public FileToolsSettingsProvider()
            : base(Path.Combine(AppContext.BaseDirectory, "FileTools.json"))
        {
        }

        public override string DisplayName => "File Tools";

        public FileToolsSettings Current { get; } = new();

        public string WorkspaceFolder { get; private set; } = "C:\\";

        public override IReadOnlyList<ToolSettingDefinition> GetSchema() => Schema;

        protected override JObject CreateDocument()
        {
            var document = base.CreateDocument();
            try
            {
                if (!File.Exists("settings.json"))
                    return document;
                var legacy = JObject.Parse(File.ReadAllText("settings.json"));
                if (legacy.TryGetValue("WorkspaceFolder", out var workspace) && workspace is not null)
                    document["WorkspaceFolder"] = workspace.DeepClone();
                if (legacy["FileTools"] is not JObject options)
                    return document;
                foreach (var field in Schema)
                {
                    if (field.Key != "WorkspaceFolder" && options.TryGetValue(field.Key, out var value) && value is not null)
                        document[field.Key] = value.DeepClone();
                }
            }
            catch
            {
                // The application settings loader reports malformed legacy JSON. Fall back to schema defaults here.
            }
            return document;
        }

        protected override void ApplyToRuntime(JObject values)
        {
            WorkspaceFolder = values.Value<string>("WorkspaceFolder") ?? string.Empty;
            Current.MaxTextFileBytes = values.Value<long>("MaxTextFileBytes");
            Current.MaxReadChars = values.Value<int>("MaxReadChars");
            Current.MaxReadLines = values.Value<int>("MaxReadLines");
            Current.MaxListEntries = values.Value<int>("MaxListEntries");
            Current.MaxTreeDepth = values.Value<int>("MaxTreeDepth");
            Current.MaxGlobResults = values.Value<int>("MaxGlobResults");
            Current.MaxGrepMatches = values.Value<int>("MaxGrepMatches");
            Current.MaxGrepFiles = values.Value<int>("MaxGrepFiles");
            Current.MaxGrepFileBytes = values.Value<long>("MaxGrepFileBytes");
            Current.BinarySniffBytes = values.Value<int>("BinarySniffBytes");
        }

        private static ToolSettingDefinition Integer(
            string key,
            string displayName,
            string description,
            long defaultValue,
            long minimum,
            long maximum) => new()
            {
                Key = key,
                DisplayName = displayName,
                Description = description,
                Editor = ToolSettingEditor.Integer,
                DefaultValue = new JValue(defaultValue),
                Minimum = minimum,
                Maximum = maximum
            };
    }
}
