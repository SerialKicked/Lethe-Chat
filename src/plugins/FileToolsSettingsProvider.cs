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

        public string WorkspaceFolder { get; private set; } = "S:\\";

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
