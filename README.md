<div align="center">

# Lethe Chat

### The local LLM front-end where your character actually remembers you.

A persona-first chat harness for Windows: months-long memory, background agents, native tool calling, skills, and full roleplay tooling. All local. All yours.

[![Platform](https://img.shields.io/badge/platform-Windows%2010%2B-blue)](https://github.com/SerialKicked/Lethe-AI-Sharp)
[![Runtime](https://img.shields.io/badge/.NET-10-purple)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-CC%20BY--NC--SA%204.0-green)](LICENSE)

<!-- SCREENSHOT: hero shot of the main chat window. Save as docs/screenshots/hero.png -->
<img src="docs/screenshots/hero.png" alt="Lethe Chat - main chat window" width="900"/>

</div>

---

## Why Lethe Chat?

Most local LLM front-ends make you choose.

**Roleplay front-ends** give you characters, lorebooks and immersion, but tools and agents are an afterthought. **Agent front-ends** give you function calling, skills and web search, but their "personality" is a system prompt and their memory is a vector store that pastes random old text into the prompt.

Lethe Chat refuses to choose. It is built so a character can **live with you for months and grow in a believable way** — and under that persona, it is still a fully modern agent harness.

| | Typical RP front-end | Typical agent front-end | **Lethe Chat** |
|---|:---:|:---:|:---:|
| Characters, lorebooks, group chats | ✅ | ❌ | ✅ |
| Native tool calling, skills, deep research | ❌ | ✅ | ✅ |
| Long-term memory with summaries and facts | ❌ | ❌ | ✅ |
| Character activity while you're away | ❌ | ❌ | ✅ |
| Local-first, no accounts, no telemetry | ✅ | varies | ✅ |
| Optional AES-GCM encrypted data | ❌ | ❌ | ✅ |

---

## 🧠 A character that actually knows you

An LLM forgets everything that falls out of its context window. Lethe Chat fixes that with a **five-tier memory system** that works the way a person's memory does:

- **Right now** — the live conversation, in full detail.
- **Last week** — a clear summary of each recent session, like a running diary.
- **Months ago** — broad strokes, automatically condensed into week, month and quarter summaries.
- **You** — stable facts (your job, your cat's name, your preferences) are simply *known*, all the time, deduplicated and updated as they change.
- **Everything else** — a searchable memory vault that searches **coherent session summaries** (not noisy raw chat fragments) paired with a fact two-hop lookup and keyword triggers, surfacing whole past conversations right when they become relevant.

Instead of silently re-compressing one endless chat thread over and over at 80% context, Lethe Chat archives clean **sessions** once and rolls them up across calendar boundaries. The result: a character that says *"back in spring, when you were stressed about your exams..."* — and means it.

[**Read how the memory works →**](docs/memory-system.md)

<!-- SCREENSHOT: Memory Browser window. Save as docs/screenshots/memory-browser.png -->
<p align="center"><img src="docs/screenshots/memory-browser.png" alt="Memory Browser" width="800"/></p>

---

## 🌙 Alive while you're away

Step away from your desk, and your persona doesn't just freeze. Leave the app running while you're inactive, and the **background agent** wakes up — only when the model is idle, never while you're chatting:

- **Research** — picks up topics from your conversations, searches the web, and stores what it finds as memories it will bring up later, in its own words: *"Oh, by the way, I looked into that thing you mentioned..."*
- **Journal** — writes a daily first-person diary entry, building its own perspective on your shared history.
- **Goals** — develops intentions for your next conversations.

Come back after three days, and the greeting feels different than after twenty minutes. It knows how long you were gone.

[**Read about the background agent →**](docs/background-agent.md)

---

## 🛠️ Not just a pretty face

Under the persona sits a complete agent harness:

- **Native function calling** with live tool-activity cards, parallel calls, and multi-step tool loops (llama.cpp chat mode and OpenAI-compatible servers)
- **Skills** in the Claude Code / OpenCode `SKILL.md` format — reuse existing ones, or let the model draft new ones from your conversations
- **Web search & deep research** — DuckDuckGo or Brave, plus a multi-round research window that plans, searches, synthesizes and reports
- **Memory tools** — the model can save memories, search them, and set future-dated reminders on its own
- **Vision** — drag images into chat; tools can return images too
- **Reasoning models** — collapsible thinking blocks, toggleable, with budgets, reasoning effort, and Preserve Thinking
- **Safe by default** — system-affecting tools require explicit confirmation (with optional custom denial reasons sent back to the model); file tools are sandboxed to a workspace folder; toolsets are assigned **per character**

[**Read about tools and skills →**](docs/tools-and-skills.md)

---

## 🔒 Local. Encrypted if you want it. Yours.

- **Local by design** — llama.cpp, KoboldCpp, LM Studio, or a model loaded directly into the app. No accounts, no telemetry, no cloud. Even the memory embeddings are computed on your machine.
- **Encrypted if you want it** — password-protect a character and its chat logs and memories are sealed with **AES-GCM**. Without the password, the data is gone. That's the point.
- **Everything on disk is inspectable** — plain JSON for unprotected characters, in the app's own folder. Backing up the folder backs up everything.

[**Read about privacy →**](docs/privacy-and-encryption.md)

---

## ⚡ One click from model file to conversation

Lethe Chat **downloads and manages llama.cpp for you**. The built-in Setup Wizard detects your GPU and fetches official Windows builds from GitHub releases (or points to your existing `llama-server.exe`), then:

- Browse a **model library** with per-model launch profiles (context, GPU layers, cache quantization, reasoning, templates, default sampler preset, custom args)
- **Vision and chat templates auto-detected** — drop an `mmproj` or `.jinja` file next to the model and it's picked up
- **Connect in one click** — the app starts the server, streams the log live, waits for readiness, and configures itself from the server's actual capabilities
- **No orphans** — the server is tied to the app with a Windows Job Object; crash or close, and your VRAM is freed

[**Read about llama.cpp management →**](docs/llamacpp-management.md)

<!-- SCREENSHOT: model library / llama.cpp management. Save as docs/screenshots/model-library.png -->
<p align="center"><img src="docs/screenshots/model-library.png" alt="Model library" width="800"/></p>

---

## 🎭 Roleplay done right

- **Full character editor** — bio, avatar, system prompt, style, TTS voice, lorebooks, moods, schedules, tools, background tasks, per character
- **[Group chats](docs/group-chats.md)** — multiple characters in one conversation, with speaker selection by turn order, mention, or the LLM itself. Toggles on and off mid-story without losing anything
- **SillyTavern-compatible lorebooks** — import World Info files, with And/Or/Not logic, trigger chances, durations, and optional keyword-less semantic triggering
- **Modular mood system & daily schedules** — characters that change over time and know what time it is
- **Output filters** — anti-slop phrase lists, formatting fixes, optional emoji removal
- **Editors for everything** — scenarios, system prompts, instruct formats, sampler presets, all with bundled content

[**Read about characters and roleplay →**](docs/characters-and-roleplay.md)

---

## 🔍 See everything it does

A memory system you can't inspect is a black box. Lethe Chat opens it up:

- **Memory Browser** — view, edit, delete any memory or fact; test what a sentence would recall
- **Chat History Manager** — browse sessions, regenerate summaries, re-embed, rebuild long-term memory
- **Full prompt viewer** — the exact prompt sent to the model, every layer visible
- **Live status** — context window usage, color-coded system log, `/recall` and other slash commands

[**Read about transparency →**](docs/transparency-and-control.md)

---

## 📸 Gallery

<!-- SCREENSHOTS: replace the placeholders below. Suggested shots:
     - group chat in action
     - character editor
     - deep research window
     - a character surfacing a memory / "welcome back" moment
-->
<p align="center">
  <img src="docs/screenshots/group-chat.png" alt="Group chat" width="45%"/>
  <img src="docs/screenshots/character-editor.png" alt="Character editor" width="45%"/>
</p>
<p align="center">
  <img src="docs/screenshots/deep-research.png" alt="Deep research" width="45%"/>
  <img src="docs/screenshots/welcome-back.png" alt="Welcome back" width="45%"/>
</p>

---

## 🚀 Getting started

1. **Download** the latest release and extract it anywhere — or [build from source](docs/getting-started.md#from-source).
2. **Follow the Setup Wizard** — downloads official Windows `llama.cpp` builds automatically (or connects to KoboldCpp / LM Studio / any OpenAI-compatible server) and registers your `.gguf` folders.
3. **Pick a character and chat.** Sessions, summaries and memories build up automatically. Nothing to configure.

[**Full getting started guide →**](docs/getting-started.md) · [**Tutorial: build your first companion character →**](docs/tutorial-first-character.md)

### Supported backends

| Backend | Highlights |
|---|---|
| **llama.cpp** (recommended) | Fully managed by the app; exact token counts, native tools, vision, advanced samplers, grammars. ik_llama.cpp supported. |
| **KoboldCpp** | Text completion; the only backend with text-to-speech. |
| **OpenAI-compatible** | LM Studio, Text Generation WebUI, and friends. |
| **Internal** | Run a GGUF model directly inside the app, no server needed. |

## 🔎 Requirements and honest limits

- Windows 10+, a local or LAN backend, and enough context for the memory system (**6K+ tokens** used at baseline before live chat or tools): plan for **16K** for solo chat, or **24K–32K+** with tools, reasoning, or group chats
- The memory system leans heavily on the model: skip pre-mid-2025 or tiny "nano" models — modern models like **Gemma 4 31B** or **Qwen 3+** are the kind of baseline you want
- Tool calling needs a chat-mode backend; TTS is KoboldCpp-only; embeddings are English-oriented

[**Models, context & token budgets →**](docs/models-and-context.md) · [**Full limitations list →**](docs/limitations.md) · [**Recommended models (Hugging Face collections) →**](https://huggingface.co/SerialKicked/collections)

## 📖 Documentation

The full documentation lives in [`docs/`](docs/README.md):

**Start Here** — [Getting Started](docs/getting-started.md) · [Models, Context & Token Budgets](docs/models-and-context.md) · [First Companion Tutorial](docs/tutorial-first-character.md)
**Memory** — [The Memory System](docs/memory-system.md) (overview, comparison, five tiers, topical recall, life cycle) · [Prompt Assembly](docs/prompt-assembly.md)
**The Persona** — [Background Agent](docs/background-agent.md) · [Characters & Roleplay](docs/characters-and-roleplay.md) · [Group Chats](docs/group-chats.md)
**The Harness** — [Tools, Skills & Agents](docs/tools-and-skills.md) · [llama.cpp Management](docs/llamacpp-management.md)
**The Fine Print** — [Privacy & Encryption](docs/privacy-and-encryption.md) · [Transparency & Control](docs/transparency-and-control.md) · [Limitations](docs/limitations.md)

## License

Lethe Chat is under [CC BY-NC-SA 4.0](LICENSE). You may not use this code for commercial purposes.

Built on [LetheAISharp](https://github.com/SerialKicked/Lethe-AI-Sharp), which does the heavy lifting.
