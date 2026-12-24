using LetheAISharp.LLM;
using LetheChat.Plugins;

namespace LetheChat.Files
{
    public interface ICharacter : IBasePersona
    {
        new CharBrain Brain { get; }
        bool CanInitiateChat { get; set; }
        string Icon { get; set; }
        TimedLockPlugin LockManager { get; }
        ToggleMonitorSettings LockSettings { get; set; }
        Image Portrait { get; }
        bool Protected { get; set; }
        string TTSVoice { get; set; }

        void ClearChatHistory(bool deletefile = true);
    }
}