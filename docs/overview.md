# Overview

## The problem

An LLM has no memory of its own. Everything it "knows" about you has to fit in its context window, usually a few tens of thousands of tokens. Most chat programs handle this in one of three ways:

- They keep the most recent messages and silently drop everything older, so the character forgets.
- They let one thread grow until context fills up, then repeatedly re-compress the whole history into an increasingly blurry summary blob.
- They bolt on a vector database that searches raw chat messages ("sentence vs. sentence") and pastes random, out-of-context snippets into the prompt.

Meanwhile, the front-end landscape is split in two camps:

- **Roleplay front-ends** are great at characters, lorebooks and immersion, but treat tools and agents as an afterthought.
- **Assistant/agent front-ends** have solid function calling, skills and web search, but their "personality" is a system prompt and their memory, at best, is a generic vector store.

## What Lethe Chat is

Lethe Chat is built to do both. It is a **persona-first** application, designed so a character can live with you for months and grow in a believable way. Under that persona, it still offers modern capabilities: native tool calling, skills, web and deep research, vision, and background agents.

It models memory more like a person's:

- **Recent things** are remembered in full detail.
- **Last week** is remembered as a clear summary of each conversation.
- **Months ago** are remembered as broad strokes ("that was the month we talked about moving").
- **Stable facts about you** (your job, your pet's name, your preferences) are simply *known*, all the time.
- **Specific topics** come back to mind when they become relevant again, the way a word or a subject reminds you of something.

The result is a character that does not just recall facts on demand. It carries a sense of shared history: continuity, callbacks to older conversations, and knowledge of you that builds up over time.

## Design philosophy

### Local mostly, on purpose

Lethe Chat is designed for local deployment. The recommended backend is [llama.cpp](https://github.com/ggml-org/llama.cpp), running on your machine or your LAN. KoboldCpp, any OpenAI-compatible server, and an internal backend (a GGUF model loaded directly into the app) are also supported. There are no accounts, no telemetry, and no cloud dependency.

### Data is encrypted if you want it to be

Characters can be password-protected. Their chat logs and memories are then encrypted with AES-GCM. Without the password, the data cannot be recovered. See [Privacy and Encryption](privacy-and-encryption.md).

### A full harness, roleplay-oriented

Lethe Chat has the feature set of a basic agent harness: native function calling with parallel calls and multi-step loops, loadable skills in the Claude Code / OpenCode `SKILL.md` format, web search and deep research, vision, and a plugin system. But everything is wired through the persona: tools are assigned per character, research results become memories the character brings up in its own words, and background tasks run as the character, not as a faceless scheduler.

## Where the intelligence lives

Almost everything described in this documentation (memory tiers, retrieval, prompt assembly, background tasks, tool loops) is implemented in the **LetheAISharp** library. Lethe Chat provides the user interface, the data editors, the llama.cpp process management, and the runtime environment around it.

## Reading guide

- New to the app: start with [Getting Started](getting-started.md).
- Curious about the memory: read [The Memory System](memory-system.md) — the flagship deep-dive covering the five tiers, topical recall, and the memory life cycle.
- Want the agentic side: [Tools, Skills and Agents](tools-and-skills.md) and [The Background Agent](background-agent.md).
- Setting up models: [llama.cpp Management](llamacpp-management.md).
