# Privacy and Encryption

## Local by design

Lethe Chat is designed for local deployment:

- Backends run on your machine or your LAN (llama.cpp, KoboldCpp, LM Studio, or a model loaded directly into the app).
- There are no accounts, no telemetry, and no cloud dependencies.
- Embeddings for semantic memory search are computed locally (gte-large, via LLamaSharp). Nothing is sent to an external embedding service.
- All data lives in the application's working directory. See [Getting Started](getting-started.md#where-your-data-lives).

The only features that reach the network are the ones you explicitly enable or trigger: web search (DuckDuckGo, or Brave with your own API key), page fetching, deep research, and the optional built-in `llama.cpp` downloader (which fetches official Windows builds from GitHub releases when requested). A character with no web tools assigned has no network access at all.

## Optional per-character encryption

Characters can be **password-protected**. When a password is set:

- The character's **chat logs and memories are encrypted with AES-GCM**.
- The data on disk is unreadable without the password.

### What this means in practice

- Encryption is opt-in, per character. Unprotected characters stay in plain JSON for easy inspection and backup.
- **The password is not recoverable.** If you lose it, the encrypted data is gone. AES-GCM is authenticated encryption; there is no backdoor and no reset mechanism.
- Protection covers the character's logs and memories at rest. While the app is running and the character is loaded, the data is decrypted in memory so the model can use it.

## Sandboxing of tools

Tool safety is a separate layer from encryption:

- File tools are limited to a workspace folder.
- Tools that can affect your system require explicit confirmation, showing the tool name and arguments before anything runs.
- Tools are assigned per character, so a character that has no business touching files never gets the option.

See [Tools, Skills and Agents](tools-and-skills.md) for details.
