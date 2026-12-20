# Honest Limitations

Lethe Chat is ambitious, and it is fair to be clear about where the edges are.

## Model and context requirements

- **Model generation and size matter a lot.** The memory system relies on the model for structured summaries, fact extraction, long-context recall, and tool calling. Pre-mid-2025 models (like Llama 2 or older fine-tunes) and tiny "nano" models (1B–4B) will produce noticeably poor results. Aim for modern mid-to-large models (e.g., Gemma 4 31B or Qwen 3+); see [Models, Context & Token Budgets](models-and-context.md).
- **Memory and tools eat real context.** With default budgets, the system prompt and memory tiers already consume **6K+ tokens** before live chat even starts, and enabling tool calling adds several thousand more. **16K** is the realistic floor for solo chat without tools, and **24K–32K+** is strongly recommended with tools, reasoning, or group chats (below 12K requires trimming the memory budgets in Settings).

## Performance

- **Archiving sessions takes time.** Ending a session triggers several LLM passes (summary, facts, period summaries). It takes anywhere from seconds to minutes depending on your hardware, and the first period-summary pass on a long existing history can take a while.

## Language

- **The embedding model is English-oriented.** gte-large works best in English, so semantic recall in other languages is weaker. Keyword triggers are not affected.

## Backend constraints

- **Tool calling requires a chat-mode backend.** It works with llama.cpp in chat mode and with OpenAI-compatible servers. It does not work with KoboldCpp, text-completion mode or the internal backend.
- **Text-to-speech is KoboldCpp-only.**
- **Exact token counting is llama.cpp-only.** Other backends use estimates for context management.

## Workflow

- **Sessions are manual by design.** Rather than silently compressing one endless chat thread at 80%+ context, Lethe Chat expects you to end a sitting and start a new session from time to time. It is a small habit shift, though *FitAll* mode keeps recent context flowing smoothly across sessions; see [The Memory System](memory-system.md#how-this-compares-to-other-systems) for why this trade-off pays off.

## Setup

- **Models and hardware tuning are yours to choose.** The built-in Setup Wizard and Settings can download official Windows `llama.cpp` builds for you, but the app does not download `.gguf` models or guess GPU layers and context size automatically. You set a launch profile once per model, and the app takes care of the rest. See [llama.cpp Management](llamacpp-management.md).

## Platform

- **Windows only**, and designed for local or LAN backends rather than cloud APIs.

## Encryption

- **Lost passwords are final.** AES-GCM encrypted logs and memories cannot be recovered without the password. See [Privacy and Encryption](privacy-and-encryption.md).
