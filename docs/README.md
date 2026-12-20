# Lethe Chat Documentation

Lethe Chat is a Windows desktop LLM front-end built around one idea: a persona that remembers. It is local-first, optionally encrypted, and combines a full roleplay toolset (characters, lorebooks, group chats, scenarios) with a modern agent harness (native tool calling, skills, web and deep research, vision, background agents).

All LLM-side heavy lifting is done by the [LetheAISharp](https://github.com/SerialKicked/Lethe-AI-Sharp) library. Lethe Chat is the application built around it.

## What this documentation covers

| Document | Contents |
|----------|----------|
| [Overview](overview.md) | What Lethe Chat is, its design philosophy, and what makes it different |
| [Getting Started](getting-started.md) | Requirements, installation, first-run setup wizard, choosing a backend |
| [Models, Context & Token Budgets](models-and-context.md) | Real token costs (6K+ baseline before tools), context sizing, recommended modern models, and VRAM tuning |
| [Tutorial: Your First Companion Character](tutorial-first-character.md) | Step-by-step walkthrough: create a character with memory, tools, and background tasks |
| [The Memory System](memory-system.md) | Beginner overview, comparison to other systems, the five memory tiers, topical recall, and life cycle |
| [The Background Agent](background-agent.md) | How the persona lives while you are away: research, journals, goals, welcome-back |
| [Prompt Assembly](prompt-assembly.md) | How the full prompt is built on every turn |
| [Tools, Skills and Agents](tools-and-skills.md) | Native tool calling, built-in toolsets, skills, deep research, vision |
| [llama.cpp Management](llamacpp-management.md) | Managing models and the llama-server process from the app |
| [Characters and Roleplay](characters-and-roleplay.md) | Character editor, group chats, scenarios, moods, output filters |
| [Group Chats](group-chats.md) | Multi-character conversations: turn-taking modes, text vs. chat completion, memory in groups |
| [Privacy and Encryption](privacy-and-encryption.md) | Local-first design and optional AES-GCM encryption |
| [Transparency and Control](transparency-and-control.md) | Memory browser, history manager, prompt inspection, slash commands |
| [Limitations](limitations.md) | Honest constraints: model quality, context size, backends, language |

## Design tenets

- **Local mostly, on purpose.** Lethe Chat is designed for local or LAN backends (llama.cpp, KoboldCpp, LM Studio, or a model loaded directly into the app). Your conversations do not leave your machine unless you point the app at something that sends them away.
- **Your data can be encrypted.** Characters can be password-protected, which encrypts their chat logs and memories with AES-GCM. Without the password, the data is not recoverable.
- **A full harness, roleplay-oriented.** Everything expected of a modern LLM front-end is here: native tool calling, skills, web search, deep research, vision, reasoning models, background agents. But the app is built persona-first, so those capabilities serve the character rather than replace it.
- **Memory is the product.** The multi-tier memory system is the core of the app. It is covered in detail in [The Memory System](memory-system.md) and the documents that follow it.
