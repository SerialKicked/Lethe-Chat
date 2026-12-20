# Getting Started

## Requirements

- **Windows 10 or later.** Lethe Chat is a Windows desktop application (WinForms + WPF hybrid, .NET 10).
- **A backend to run models.** See [Choosing a backend](#choosing-a-backend) below.
- **A model with enough context.** At least 10K tokens of context is needed for the memory tiers to work; 16K or more is strongly recommended. See [Limitations](limitations.md).

## Installation

### From a release

Download the latest release archive, extract it anywhere, and run `LetheChat-Dev.exe`. The app is portable: settings, characters and data live in the application's working directory.

### From source

Requirements: .NET 10 SDK with Windows desktop workloads. Lethe Chat references the sibling `LetheAISharp` library, so both repositories must sit side by side:

```
Lethe Project/
  Lethe AI.sln
  LetheChat-Dev/
  LetheAISharp/
```

Build the whole solution (required, since the app references the library project):

```powershell
dotnet build "../Lethe AI.sln"
```

The executable is produced at `bin/Debug|Release/net10.0-windows10.0.17763.0/LetheChat-Dev.exe`.

## First launch

On first start, Lethe Chat creates `settings.json` in its working directory, loads the bundled content from `data/` (characters, instruction formats, sampler presets, worlds, system prompts, and more), and opens the **Setup Wizard**.

The wizard walks you through getting up and running in a few steps (and can be re-opened anytime from Settings):

1. **Choose a setup mode:**
   - **Managed llama.cpp (recommended):** Lethe Chat detects your GPU, can automatically download and install the latest official Windows `llama.cpp` release for you (or point to an existing `llama-server.exe` / `ik_llama.cpp` binary), and lets you add your `.gguf` model folders.
   - **External backend:** Configure KoboldCpp, an OpenAI-compatible server (LM Studio, Text Generation WebUI, etc.), or the internal backend, with a built-in connection test.
2. **Set up your profile and theme:** Give yourself a user name and short bio (so characters know who you are from turn one) and pick Dark or Light mode.
3. **Launch a model and chat:** Open the Model Launcher (in managed mode) to pick a `.gguf` model and connect, or head straight to the main window.

Once connected, pick one of the bundled characters — or follow [Tutorial: Your First Companion Character](tutorial-first-character.md) to build your own — and start talking. Sessions, summaries, and memories work out of the box with no extra setup.

## Choosing a backend

| Backend | Mode | Notes |
|---------|------|-------|
| **llama.cpp** (recommended) | Chat/Text | Strongest feature set: exact token counts, native tool calling, vision, advanced samplers, grammars, and automatic reasoning detection. Lethe Chat can download and manage `llama-server.exe` for you; see [llama.cpp Management](llamacpp-management.md). `ik_llama.cpp` is also supported. |
| **KoboldCpp** | Text | The only backend with text-to-speech support. No tool calling. |
| **OpenAI-compatible** | Chat | LM Studio, Text Generation WebUI, and similar servers. Token counts are estimated rather than exact. |
| **Internal** | Text | Runs a GGUF model directly inside the app via LLamaSharp, no separate server. Some features are unavailable. |

Whichever backend you choose, it is expected to run locally or on your LAN. Lethe Chat does not target cloud APIs.

## Model recommendations

The memory system leans on the model for summaries, fact extraction, and instruction following. As a rule of thumb:

- Models above roughly 8B parameters with decent instruction following work well.
- Very small models or weak instruction followers will produce noticeably worse memories.
- A list of recommended models is maintained in the author's [Hugging Face collections](https://huggingface.co/SerialKicked/collections).

## Where your data lives

Everything is stored in the application's working directory:

- `settings.json` — global settings.
- `data/chars/` — characters, including their chat logs and memories (encrypted per character if a password is set).
- `data/instruct/`, `data/params/`, `data/worlds/`, `data/sysprompts/` — instruction formats, sampler presets, lorebooks, system prompts.
- `plugins/` — plugin DLLs loaded at startup.

Backing up the folder backs up everything.
