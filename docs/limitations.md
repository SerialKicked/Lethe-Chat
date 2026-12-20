# Honest Limitations

Lethe Chat is ambitious, and it is fair to be clear about where the edges are.

## Model and context requirements

- **Model quality matters a lot.** The memory system relies on the model for summaries, fact extraction and following instructions. Small models (8B parameters or less) or weak instruction followers will produce noticeably worse memories.
- **Context size matters.** At least 10K tokens of context is needed for the memory tiers to work, and 16K or more is strongly recommended.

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
