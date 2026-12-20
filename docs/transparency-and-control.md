# Transparency and Control

A complex memory system is only trustworthy if you can see what it does. Lethe Chat lets you look inside every layer of it.

## Memory Browser

Browse all memories and known facts for the current character across three tabs:

- **Memory Browser:** filter by category, view, add, edit, or delete any memory, whatever its origin (session summaries, lorebook entries, research results, journals, goals).
- **Known Facts:** inspect extracted facts about you, including first-seen and last-seen dates, reference counts, and whether a fact is active or superseded, or delete unwanted facts.
- **Search:** run a **test semantic search** (with optional third-person conversion) to see exactly what a given sentence would recall from the vault.

Because everything is stored in the same `MemoryUnit` format (see [The Memory System](memory-system.md)), one browser covers the whole vault.

## Chat History Manager

Browse and manage sessions:

- switch back to any previous session (or move a session to the top)
- edit session titles, summaries, roleplay flags, and keyword triggers
- **regenerate summaries** for a session or run a mood check
- **re-embed** a session or everything at once (useful after changing settings or repairing data)
- **rebuild long-term period summaries** (weeks, months, quarters)

## Prompt and log inspection

- **Full prompt viewer:** see the exact, complete prompt sent to the model on the last turn, with every layer described in [Prompt Assembly](prompt-assembly.md) visible.
- **Live tool activity:** tool calls and results appear directly in the chat log as collapsible cards while they run, so you can see what tools were called and what they returned.
- **System log:** a live, color-coded log of what the app and library are doing, including memory operations and background tasks.
- **Status bar:** shows the current session's age and a color-coded progress bar of its raw chat tokens against your context limit (green, then orange above 80% and red above 90% as a cue to start a new session before anything gets missed during summarization), alongside the last turn's total prompt tokens (exact on llama.cpp) and live activity/generation status.

## Slash commands

Type `/help` in chat to list every available command. Common built-in commands include:

- `/help` — list all registered slash commands
- `/recall [memory title]` — find memories matching a title and insert them into the conversation as a system message
- `/sys [message]` — inject a system note into the conversation
- `/charlist` — list available characters and their mini bios
- `/skill [list | show <name> | load <name> | create [focus] | edit [name]]` — browse, load, draft, or edit skills from chat

## Tool confirmation

Every tool that can affect your system asks before acting. The confirmation dialog shows the tool name and its exact arguments, lets you **Allow** or **Deny** — with an optional custom **denial reason** sent back to the model when denied — and you can require confirmation for all tool calls if you prefer. See [Tools, Skills and Agents](tools-and-skills.md).
