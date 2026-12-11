using LetheAISharp.Agent.Tools;
using Newtonsoft.Json.Linq;
using System.IO;

namespace LetheChat.Plugins
{
    /// <summary>Owns the Drawing Tools JSON configuration and its one-time migration from settings.json.</summary>
    internal sealed class DrawingToolsSettingsProvider : JsonToolSettingsProvider
    {
        private static readonly IReadOnlyList<ToolSettingDefinition> Schema =
        [
            Integer("DrawingCanvasWidth", "Canvas width", "Width in pixels of newly created drawing canvases.", 800),
            Integer("DrawingCanvasHeight", "Canvas height", "Height in pixels of newly created drawing canvases.", 600)
        ];

        public DrawingToolsSettingsProvider()
            : base(Path.Combine(AppContext.BaseDirectory, "DrawingTools.json"))
        {
        }

        public override string DisplayName => "Drawing Tools";

        public int CanvasWidth { get; private set; } = 800;

        public int CanvasHeight { get; private set; } = 600;

        public override IReadOnlyList<ToolSettingDefinition> GetSchema() => Schema;

        protected override JObject CreateDocument()
        {
            var document = base.CreateDocument();
            try
            {
                if (!File.Exists("settings.json"))
                    return document;
                var legacy = JObject.Parse(File.ReadAllText("settings.json"));
                foreach (var field in Schema)
                {
                    if (legacy.TryGetValue(field.Key, out var value) && value is not null)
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
            CanvasWidth = values.Value<int>("DrawingCanvasWidth");
            CanvasHeight = values.Value<int>("DrawingCanvasHeight");
        }

        private static ToolSettingDefinition Integer(string key, string displayName, string description, int defaultValue) => new()
        {
            Key = key,
            DisplayName = displayName,
            Description = description,
            Editor = ToolSettingEditor.Integer,
            DefaultValue = new JValue(defaultValue),
            Minimum = 1,
            Maximum = int.MaxValue
        };
    }
}
