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

On first start, the app creates `settings.json` in its working directory and loads the bundled content from `data/` (characters, instruction formats, sampler presets, worlds, system prompts, and more).

A sensible first-run order:

1. **Pick a backend** in the settings and point the app at it.
2. **Load a model** (or let the app launch llama-server for you; see [llama.cpp Management](llamacpp-management.md)).
3. **Pick or create a character.** The bundled characters are usable starting points; the character editor is documented in [Characters and Roleplay](characters-and-roleplay.md). For a guided walkthrough, see [Tutorial: Your First Companion Character](tutorial-first-character.md).
4. **Chat.** Sessions, summaries and memories build up automatically as you go. Nothing needs to be configured for the memory system to start working.

## Choosing a backend

| Backend | Mode | Notes |
|---------|------|-------|
| **llama.cpp** (recommended) | Chat/Text | Strongest feature set: exact token counts, native tool calling, vision, advanced samplers, grammars. The app can manage `llama-server.exe` for you; see [llama.cpp Management](llamacpp-management.md). ik_llama.cpp is also supported. |
| **KoboldCpp** | Text | The only backend with text-to-speech support. No tool calling. |
| **OpenAI-compatible** | Chat | LM Studio, Text Generation WebUI, and similar servers. Token counts are estimated rather than exact. |
| **Internal** | Text | Runs a GGUF model directly inside the app via LLamaSharp, no separate server. Some features are unavailable. |

Whichever backend you choose, it must run locally or on your LAN. Lethe Chat does not target cloud APIs.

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
