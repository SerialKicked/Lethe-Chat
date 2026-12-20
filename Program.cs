using LetheAISharp.Files;
using LetheAISharp.LLM;
using Newtonsoft.Json;
using System.IO;
using LetheChat.Files;
using LetheChat.Plugins;

namespace LetheChat
{
    internal static class Program
    {
        public static MainForm? BigForm { get; private set; }
        public static LetheChatSettings Settings { get; set; } = new LetheChatSettings();
        public static LlamaCppProcessManager LlamaCppProcess { get; } = new LlamaCppProcessManager();

        public static SpeechRecognizer Audio { get; } = new SpeechRecognizer();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            bool settingsExisted = File.Exists("settings.json");
            if (!settingsExisted)
            {
                Settings = new LetheChatSettings();
                File.WriteAllText("settings.json", JsonConvert.SerializeObject(Settings, Formatting.Indented));
            }
            var str = File.ReadAllText("settings.json");
            Settings = JsonConvert.DeserializeObject<LetheChatSettings>(str)!;

            // Existing installs from before onboarding was introduced already have a configured backend;
            // auto-mark onboarding complete so returning users aren't interrupted on upgrade.
            if (settingsExisted && !Settings.OnboardingCompleted &&
                (!string.IsNullOrWhiteSpace(Settings.PathToLlamaCppServer) ||
                 Settings.ModelDirectories.Count > 0 ||
                 !Settings.ManagedLlama))
            {
                Settings.OnboardingCompleted = true;
                File.WriteAllText("settings.json", JsonConvert.SerializeObject(Settings, Formatting.Indented));
            }

            LLMEngine.Settings = Settings;

            if (File.Exists("data/banlist.json"))
            {
                var banstr = File.ReadAllText("data/banlist.json");
                LLMEngine.BannedSearchWords = JsonConvert.DeserializeObject<BanList>(banstr)!;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            AppDomain.CurrentDomain.ProcessExit += (_, _) => LlamaCppProcess.Dispose();
            DataFiles.LoadDB();
            BigForm = new MainForm();
            Application.Run(BigForm);
        }

        public static void ApplyContextPluginSettings()
        {

        }
    }
}