# Tools, Skills and Agentic Features

The persona focus does not come at the expense of capability. When the model and backend support it, Lethe Chat offers a full agent feature set.

## Native function calling

- Uses the backend's **native tool calling** (llama.cpp in chat mode, or any OpenAI-compatible server), not a fragile text-based imitation.
- **Live tool activity:** tool calls and results appear in real time in the chat log as collapsible cards (with execution timing) while the model works, so you can follow multi-step chains as they happen.
- **Parallel tool calls:** the model can request several tools in a single turn when the backend and model support it.
- **Multi-step tool loops:** the model can call tools, read the results, and call more, up to a configurable limit (10 rounds by default). It is then asked to give its final answer.
- **Robust handling:** a tool call cut off mid-generation is retried instead of being executed half-written, malformed tool chains are validated/repaired, and old tool chains are pruned from context automatically.
- **Tools can return images** to vision models (for example, "look at this file").
- **Confirmation with optional denial reasons:** tools that can affect your system require explicit approval. A dialog shows the tool name and its arguments, and you choose Allow or Deny — and if you deny a call, you can type a short reason that is sent back to the model so it knows why and can adjust course. You can also require confirmation for every tool call.
- **Per-character toolsets and per-tool configuration:** each character can have its own set of allowed tools, configurable tool libraries expose a dedicated Settings dialog (such as workspace folders for File Tools and Drawing Tools), and toolset system instructions can be customized.

<!-- SCREENSHOT: Tool confirmation dialog showing tool name, arguments, and optional denial reason field. Save as docs/screenshots/tool-confirm.png -->
<p align="center"><img src="screenshots/tool-confirm.png" alt="Tool call confirmation dialog" width="640"/></p>

## Built-in toolsets

- **Web Search:** web search (DuckDuckGo, or Brave with an API key), full page extraction, current date.
- **Memory Tools:** the model can save memories on its own, search them (also by date), and create reminders and schedule entries. The persona can decide by itself that something is worth remembering. Combined with future-dated memories, this enables genuine reminders; see [Memory Life Cycle](memory-system.md#memory-life-cycle).
- **Media:** viewing images.
- **Skills:** see below.
- **App tools:** a drawing canvas, sandboxed file tools (limited to a workspace folder, with confirmation before opening anything), location, and a timer/lock plugin.
- **Plugins:** additional toolsets can be loaded from DLLs placed in the `plugins/` folder.

## Skills

Lethe Chat supports **skills** in the same `skill-name/SKILL.md` format used by Claude Code and OpenCode, so existing skills can be reused.

- Skills can be toggled on or off independently of other tools and plugins.
- Skills are found by a mix of keyword and semantic search.
- With tool calling, the model can **search and load** skills on demand. It can also create or update them, if you allow it, with confirmation.
- Without tool calling, matching skills can be suggested or injected into the context automatically.
- A skill editor is included, and it can **draft a new skill from the current conversation** (also reachable via `/skill create`).
- Imported skills start disabled until you review them.

## Deep research

A dedicated Deep Search window runs a multi-round research process: plan, search, collect findings, synthesize, decide whether more rounds are needed, and write a final report. This is separate from the per-character background research tasks described in [The Background Agent](background-agent.md); it is an interactive, on-demand tool.

<!-- SCREENSHOT: Deep Search window with a finished report. Save as docs/screenshots/deep-research.png -->
<p align="center"><img src="screenshots/deep-research.png" alt="Deep Research window" width="800"/></p>

## Vision

- Images can be dragged into the chat and sent to vision-capable models.
- On llama.cpp, vision is enabled automatically when a matching `mmproj` file is found next to the model. See [llama.cpp Management](llamacpp-management.md).
- Tools can also return images to the model mid-conversation.

## Reasoning models

Reasoning ("thinking") models are fully supported:

- Their reasoning is shown in collapsible blocks in the chat log.
- Thinking can be turned on or off per model, with a configurable **reasoning budget** and **reasoning effort** (in chat completion mode).
- **Preserve Thinking** (optional, auto-detected on llama.cpp) keeps recent assistant thinking blocks in context across turns for models designed to use them, with a configurable cap on how many recent turns to preserve.

## Backend requirements

Tool calling requires a chat-mode backend: llama.cpp in chat mode or an OpenAI-compatible server. It does not work with KoboldCpp, text-completion mode, or the internal backend. See [Limitations](limitations.md).
