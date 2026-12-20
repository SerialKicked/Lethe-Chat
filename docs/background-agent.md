# The Background Agent: A Persona That Lives While You Are Away

A large part of what makes a persona feel real is that things happen *between* conversations. Lethe Chat includes a background agent system that wakes up while the app and backend are left running and you have been inactive past a configurable threshold (30 minutes by default). It runs only for the currently loaded character and only while the model is idle, so it never competes with your chat.

## Background tasks

Tasks are assigned **per character**, in the character editor's **Agentic Abilities** tab. Each task includes a description explaining what it does and a **Configure Task...** dialog for per-character options:

### Research tasks

Research tasks look at the current or the last archived session, find topics the character could learn more about, search the web, merge the results into a coherent summary and store them as "eureka" memories (see [Memory Life Cycle](memory-system.md#memory-life-cycle)). The next time you chat, the character can bring up what it found, in its own words, when the conversation gets close to the topic.

### Journal task

The journal task writes a daily first-person journal entry from the character's point of view. Over time, this gives the persona its own perspective on your shared history, not just a record of it. Journal entries are regular memories: searchable, editable, and recallable like everything else.

### Goal tasks

Goal tasks (goal designer, session goals, custom goals) give the character topics or intentions it wants to pursue in upcoming conversations. These expire naturally if they never come up, so an old goal cannot haunt the chat forever.

## Welcome back

When you come back after a longer absence (4 hours by default), the character gets a **welcome-back context**:

- how long you were gone
- its schedule and mood (if enabled)
- notes from background tasks that ran while you were away
- any memories set to come up on your return (`UserReturn` insertion mode)

A greeting after three days apart can then feel different from one after twenty minutes.

<!-- SCREENSHOT: A "welcome back" greeting after a longer absence, or a character naturally bringing up a background research memory. Save as docs/screenshots/welcome-back.png -->
<p align="center"><img src="screenshots/welcome-back.png" alt="Welcome back greeting" width="800"/></p>

## Moods, schedules and personal notes

- **Mood system (optional):** moods are modular. Each mood is its own component, and they all work together to shape the character's behavior over time. Because moods are a plugin point rather than a fixed list, plugins can add new ones.
- **Daily schedule (optional):** the character can have a routine, which feeds into how it responds at different times of day.
- **Self-edited personal field:** the character can maintain its own notes about itself, which go into its system prompt.

## Safety properties

- Background work only runs when the model is idle and you have been inactive past the configured threshold. It never interrupts or slows down an active chat.
- Everything the background agent produces lands in the normal memory system, so it is visible, editable and deletable in the Memory Browser. Nothing happens in a black box. See [Transparency and Control](transparency-and-control.md).
