# Getting Started

This guide gets you from download to your first conversation — whether you have been running local models for years or this is your first time.

## New to local AI? Four terms to know

If you have mostly used cloud chatbots (ChatGPT, Claude, etc.), local AI uses a few terms you will see throughout these docs:

- **Model (`.gguf` file):** The AI itself, stored as a single file on your hard drive (typically 4–20+ GB depending on size). You download models yourself — usually from Hugging Face.
- **Backend (`llama.cpp`, LM Studio, etc.):** The engine that loads the model file onto your GPU/RAM and generates replies. Lethe Chat is the front-end app that talks to that engine — and for `llama.cpp`, Lethe Chat can download and run the engine for you automatically.
- **Context window (measured in tokens):** The model's short-term working memory on a single turn. Roughly 1 token ≈ 3/4 of an English word, so 16K tokens is around 12,000 words.
- **GPU layers:** How much of the model gets loaded into your graphics card's VRAM (fast) vs. system RAM (slower). More layers on GPU = faster replies, up to what fits in your VRAM.

If you already know all this, skip straight to [Requirements](#requirements).

## Requirements

- **Windows 10 or later.** Lethe Chat is a Windows desktop application (WinForms + WPF hybrid, .NET 10).
- **A backend to run models.** The easiest path is **Managed llama.cpp**, which the Setup Wizard downloads for you automatically. See [Choosing a backend](#choosing-a-backend) below.
- **A model with enough context.** Default memory tiers alone use **6K+ tokens** before live chat or tools: aim for **16K context** for solo chat without tools, and **24K–32K+** if you enable tool calling, reasoning, or group chats. See [Models, Context & Token Budgets](models-and-context.md).

## Installation

### From a release

Download the latest release archive, extract it anywhere, and run `LetheChat-Dev.exe`. The app is portable: settings, characters, and data live in the application's working directory.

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

<!-- SCREENSHOT: First-run Setup Wizard (Welcome or llama.cpp download step). Save as docs/screenshots/setup-wizard.png -->
<p align="center"><img src="screenshots/setup-wizard.png" alt="Lethe Chat Setup Wizard" width="800"/></p>

The wizard walks you through getting up and running in a few steps (and can be re-opened anytime from Settings):

1. **Choose a setup mode:**
   - **Managed llama.cpp (recommended):** Lethe Chat detects your GPU, can automatically download and install the latest official Windows `llama.cpp` release for you (or point to an existing `llama-server.exe` / `ik_llama.cpp` binary), and lets you add the folder(s) where you keep your `.gguf` model files. *(Don't have a model yet? See [Model recommendations](#model-recommendations) below.)*
   - **External backend:** Configure KoboldCpp, an OpenAI-compatible server (LM Studio, Text Generation WebUI, etc.), or the internal backend, with a built-in connection test.
2. **Set up your profile and theme:** Give yourself a name and a short bio (so characters know who you are from turn one) and pick Dark or Light mode.
3. **Launch a model and chat:** Open the Model Launcher (in managed mode) to pick a `.gguf` model, set its context size and GPU layers once, and click **Save & Launch**.

Once connected, pick one of the bundled characters — or follow [Tutorial: Your First Companion Character](tutorial-first-character.md) to build your own — and start talking.

## The one habit to pick up: Sessions

Almost everything in Lethe Chat's memory system is automatic, except for one small decision you make: **ending a session when a sitting is over**.

Instead of letting one endless thread grow forever until the app has to silently crush it down, Lethe Chat organizes your chat into **sessions** — roughly one sitting, one day, or one distinct topic or roleplay scene.

<!-- SCREENSHOT: Main window showing the green "Start New Session" button in the sidebar and the session token counter in the bottom status bar. Save as docs/screenshots/start-new-session.png -->
<p align="center"><img src="screenshots/start-new-session.png" alt="Start New Session button and status bar" width="800"/></p>

Here is all you need to know:

- **How to end a session:** Click the green **`Start New Session`** button in the sidebar. A progress window appears briefly while the model summarizes the session and extracts facts about you.
- **Closing the app does *not* end a session.** If you close Lethe Chat and reopen it later, you pick up right where you left off in the same session. Archiving only happens when you click **`Start New Session`**.
- **When to click it:** Good moments are at the end of a day or sitting, when you wrap up a long topic or roleplay scene, or whenever the **session bar at the bottom of the window** turns orange or red. That bar tracks how long the current session has been running and how many tokens the *raw chat messages in this session* take compared to your model's context limit — not the whole prompt, just the chat that will get summarized. When it turns orange (>80%) or red (>90%), it is time to start a new session unless you are fine with parts of the conversation getting cut out before summarization.
- **Your character will *not* get amnesia.** In the default *FitAll* mode, the app still keeps as much of your previous session(s) verbatim in context as fits, so starting a new session feels completely seamless while cleanly archiving your history in the background.

If you are curious why Lethe Chat uses manual sessions instead of auto-compression at 80% context — and how those sessions turn into weekly, monthly, and quarterly memories — see [The Memory System](memory-system.md).

## Choosing a backend

| Backend | Mode | Notes |
|---------|------|-------|
| **llama.cpp** (recommended) | Chat/Text | Strongest feature set: exact token counts, native tool calling, vision, advanced samplers, grammars, and automatic reasoning detection. Lethe Chat can download and manage `llama-server.exe` for you; see [llama.cpp Management](llamacpp-management.md). `ik_llama.cpp` is also supported. |
| **KoboldCpp** | Text | The only backend with text-to-speech support. No tool calling. |
| **OpenAI-compatible** | Chat | LM Studio, Text Generation WebUI, and similar servers. Token counts are estimated rather than exact. |
| **Internal** | Text | Runs a GGUF model directly inside the app via LLamaSharp, no separate server. Some features are unavailable. |

Whichever backend you choose, it is expected to run locally or on your LAN. Lethe Chat does not target cloud APIs.

## Model recommendations

The memory system leans hard on the model for summaries, fact extraction, long-context recall, and tool calling. In short:

- **Pick a modern model (mid-2025 or newer):** Skip old models (Llama 2, early fine-tunes) and tiny "nano" models (1B–4B). Look for strong modern 12B–32B+ models (or comparable MoEs) — for example, **Gemma 4 31B** (or derivatives) or the **Qwen 3 / 3.5+** family.
- **Give it real context:** Plan for **16K** for solo chat without tools, and **24K–32K+** once you enable tool calling, reasoning, or group chats (the default memory system alone already uses ~6K+ tokens before chat starts).
- **Quantization:** Look for `.gguf` files around `Q4_K_M`–`Q6_K`.
- **Curated picks:** A maintained list of recommended models lives in the author's [Hugging Face collections](https://huggingface.co/SerialKicked/collections) (linking to original model authors — click **Quantizations** on any model page or search the model name + `GGUF` to grab a `.gguf` file).

For the full token-budget breakdown, VRAM/KV-cache tips, and tuning advice, see [Models, Context & Token Budgets](models-and-context.md).

## Where your data lives

Everything is stored in the application's working directory:

- `settings.json` — global settings.
- `data/chars/` — characters, including their chat logs and memories (encrypted per character if a password is set).
- `data/instruct/`, `data/params/`, `data/worlds/`, `data/sysprompts/` — instruction formats, sampler presets, lorebooks, system prompts.
- `plugins/` — plugin DLLs loaded at startup.

Backing up the folder backs up everything.
