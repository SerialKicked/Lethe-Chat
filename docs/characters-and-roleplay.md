# Characters and Roleplay

## The character editor

Each character is a self-contained persona with its own configuration:

- bio, mini bio (used for group chats and `/charlist`), first messages, default scenario, and avatar
- optional per-character system prompt and writing style guidelines
- lorebooks
- TTS voice (KoboldCpp only)
- allowed tools and background tasks, with per-task configuration (see [Tools, Skills and Agents](tools-and-skills.md) and [The Background Agent](background-agent.md))
- sense of time, IRL dates in summaries, mood system, daily schedule, and self-maintained personal notes
- optional timer plugin
- password protection (see [Privacy and Encryption](privacy-and-encryption.md))

Characters own their history and their memories. Switching characters switches the whole world: sessions, facts, journals, and recalled topics are all per character.

Sampler presets are chosen globally in the main window — or assigned **per model** when using managed llama.cpp (see [llama.cpp Management](llamacpp-management.md)) — since modern models depend far more on model-specific sampling than character-specific sampling.

## Group chats

Several characters can share one conversation: your current character stays the host and owns the shared history, guests bring their own memories and moods, and you can toggle the whole thing on and off mid-story. Turn-taking can be manual, by name mention, round robin, or decided by the LLM itself.

Group chat has enough depth to deserve its own document — including why text completion is its natural home: see [Group Chats](group-chats.md).

## Scenarios, prompts, formats and samplers

All the supporting pieces have their own editors and ship with presets:

- **Scenarios** set the scene for a conversation.
- **System prompts** are reusable and can be shared between characters.
- **Instruct formats** define how the prompt is wrapped for each model family; many ship with the app, and llama.cpp models can override them with a `.jinja` template (see [llama.cpp Management](llamacpp-management.md)).
- **Sampler presets** cover temperature, top-p/top-k, penalties and the advanced samplers llama.cpp exposes.

## Output quality filters

Optional post-processing keeps the text clean:

- an **anti-slop** phrase list, filtering overused LLM-isms
- **roleplay formatting fixes**
- optional **emoji removal**

These run as context plugins at the output stage; see [Prompt Assembly](prompt-assembly.md).

## Moods and schedules

Characters can have an evolving, modular mood system and a daily routine. Both are optional and configured per character. They feed into prompt assembly and the welcome-back context; see [The Background Agent](background-agent.md).
