# llama.cpp Management

If you are new to local AI, think of `llama.cpp` as the engine and a `.gguf` file as the model's brain. `llama.cpp` is the recommended backend, and Lethe Chat **downloads and manages it** directly from the frontend. Once you run the Setup Wizard (or point it at your server and model folders), you never have to touch a command line or batch file again.

<!-- SCREENSHOT: Model Library / llama.cpp launch profile window, ideally with green mmproj/jinja indicators visible. Save as docs/screenshots/model-library.png -->
<p align="center"><img src="screenshots/model-library.png" alt="llama.cpp Model Library" width="800"/></p>

## Setup

You do not even have to fetch `llama.cpp` by hand:

- **Automatic download:** Both the first-run **Setup Wizard** and **Settings -> Backend** include a **Download / Update llama.cpp** dialog. It detects your GPU, lists the matching official Windows builds from GitHub releases, downloads and extracts the archive, and wires up `llama-server.exe` automatically.
- **Manual path:** If you already have `llama-server.exe` installed (or build it yourself), enable *"Allow Lethe Chat to manage Llama.cpp directly"* in Settings and point it to your executable.

[ik_llama.cpp](https://github.com/ikawrakow/ik_llama.cpp) is supported too, through a dedicated option that leaves out the arguments it doesn't support.

## Model library

Add one or more folders, and Lethe Chat scans them for `.gguf` models and builds a model library. Each model keeps **its own launch profile**:

- context size, GPU layers, threads, port, and KV cache GPU offload
- KV cache quantization (`Q8_0` / `Q5_0` / `Q4_0`), flash attention, checkpoints, and mlock / mmap — see [Models, Context & Token Budgets](models-and-context.md) for sizing context and fitting 24K–32K+ into VRAM
- reasoning on/off and reasoning budget
- the matching instruct template and **default sampler preset** (applied automatically when the model loads)
- any extra command-line arguments for advanced use

## Automatic companions

When a model is selected, the app looks in its folder for:

- an **`mmproj` file**, which is loaded automatically to enable **vision**
- a **`.jinja` chat template**, which is loaded automatically to override the built-in template

Both auto-loaders can be toggled per model, and a green indicator shows when either companion file was found.

## One-click launch

Pick a model and click **Save & Launch**. Lethe Chat then:

1. stops any server it launched before
2. starts `llama-server` in the background with that model's profile
3. shows the server log live, so you can see loading progress or errors
4. waits until the server is ready
5. connects, reads the server's capabilities (tool calling, vision, context size, reasoning support), and applies the model's instruct template and default sampler preset

Switching models is a matter of picking another one from the list.

## Clean process handling

The `llama-server` process is tied to Lethe Chat through a Windows Job Object. If the app closes, or even crashes, the server is shut down with it. No orphaned servers keep holding your VRAM in the background.

## Why llama.cpp in particular

On llama.cpp, the library can use:

- **exact token counts** for context management (OpenAI-compatible servers only allow estimates)
- **native tool calling**, **vision**, and **reasoning / Preserve Thinking** capabilities, detected automatically from the server
- **advanced samplers**
- **JSON schema / GBNF grammars**, used internally for the structured passes (session summaries, fact extraction, moods, journals)

## Other backends

- **KoboldCpp:** text completion, and the only backend with text-to-speech.
- **OpenAI-compatible servers:** LM Studio, Text Generation WebUI, and similar.
- **Internal backend:** runs a GGUF model directly in the app, no separate server.

See [Getting Started](getting-started.md#choosing-a-backend) for a feature comparison.
