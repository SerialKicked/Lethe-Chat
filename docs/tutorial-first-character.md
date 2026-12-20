# Tutorial: Your First Companion Character

This tutorial walks through creating a fully-featured character from scratch: a companion who remembers your conversations, learns facts about you, does her own research while you're away, and greets you differently depending on how long you've been gone. About 15 minutes of setup, most of it optional.

## What you'll end up with

A character with:

- a personality and a first message
- long-term memory (automatic, no configuration needed)
- web search tools she can use in conversation
- background research and a private journal that run while you're away
- a mood system and a sense of time

## Before you start

You need a running model. If you haven't done that yet, follow [Getting Started](getting-started.md) or, for the smoothest experience, [llama.cpp Management](llamacpp-management.md). Plan for **16K context** for chat alone, or **24K–32K+** since this tutorial turns on web search and memory tools; see [Models, Context & Token Budgets](models-and-context.md).

## Step 1: Set up your user persona

The memory system learns facts about *you*, so give yourself a proper identity first. (If you already filled in your name and bio during the first-run Setup Wizard, you can skip straight to Step 2 or refine it here.)

1. In the main window, select the **User** persona in the character dropdown and click **Editor**.
2. Set the **Name** to what you want characters to call you.
3. Write a few lines in the **Biography** field: who you are, what you do, what you like. This is always available to the character, and the memory system builds on it.
4. **Save Character**.

Keep it honest and brief. Three to five sentences is plenty; the character will learn the rest by talking to you.

## Step 2: Create the character

<!-- SCREENSHOT: Character Editor window. Save as docs/screenshots/character-editor.png -->
<p align="center"><img src="screenshots/character-editor.png" alt="Character Editor" width="800"/></p>

1. Open the character editor with the **Editor** button next to the character dropdown.
2. Set a **Name**. Saving with a name that doesn't exist yet creates a new character, so pick something new — we'll use *Mira* for this tutorial.
3. Write the **Biography / Description**. This is the core of the personality. Example:

   ```
   {{char}} is {{user}}'s close companion and confidante. She is warm, curious, and
   a little playful, with a dry sense of humor. She pays attention: she remembers what
   {{user}} tells her and brings it up later naturally. She has her own opinions and
   isn't afraid to disagree. She speaks casually, like a real person texting a friend,
   and never acts like an assistant unless asked to help with something specific.
   ```

   Use `{{char}}` and `{{user}}` instead of hard-coding names — the app replaces them automatically, so the character survives renames and works with any user persona. More macros are listed at the end of this tutorial.
4. Write a **First Message** (one per line; a random one is picked when a new chat starts). The first message sets the tone for the whole relationship, so make it sound like her, not like a menu of options:

   ```
   *Mira looks up from her book as you come in, marking her page with a finger.*
   There you are. I was starting to think you'd forgotten about me. How was your day?
   ```

5. Optionally set an **avatar** and a **Default Scenario** (leave it empty for an everyday, slice-of-life character).
6. Don't save yet — continue with the tabs below.

## Step 3: Style tab (optional but recommended)

- **Writing Guidance**: a few lines on how she writes. For example: `{{char}} uses italics for actions, keeps replies under three paragraphs unless storytelling, and never speaks for {{user}}.`
- **Lorebooks**: attach any world info entries she should know. Skip this for a contemporary companion; it shines for fantasy settings.

## Step 4: System Prompt tab (optional)

Leave this empty unless you want to override the app's default system prompt entirely. The default already explains how to use the character's memories and tools. If you do write one, the macro list below becomes essential — the default behaviors you skip (like `{{userfacts}}`) won't include themselves.

## Step 5: Agentic Abilities tab

This is where she stops being a chatbot.

1. Under **Tool-calling Abilities**, leave standard access on, or check **Override Standard Tool Access** and enable at least **WebSearch** and **Memory Tools**. Web search lets her look things up mid-conversation; Memory Tools let her decide on her own that something is worth remembering or set reminders.
2. Check **Allow the character to run as an agent**.
3. Under **Background Tasks**, enable the **Research** task and the **Journal** task. Research makes her investigate topics from your conversations while you're away; the journal gives her a private, first-person take on your shared history. You can select any task and click **Configure Task...** if you want to adjust its options later.
4. Leave **Allow tasks to forcefully insert memories** checked so she can actually bring up what she found.

Note: tool calling needs a chat-mode backend (llama.cpp chat mode or OpenAI-compatible). Without it, the background tasks still work, but in-conversation tools don't. See [Limitations](limitations.md).

## Step 6: Settings tab

- **Sense of Time**: enable. She'll know the real time and how long you've been away — this is what makes "you were gone all week" possible.
- **Include IRL dates in summaries**: enable for a real-life companion; disable for a pure fantasy roleplay character where calendar dates would break immersion.
- **Mood system**: enable. Her mood will drift with the conversation over time.
- **Password Protection**: optional. If you enable it, her chat logs and memories are encrypted with AES-GCM. Read [Privacy and Encryption](privacy-and-encryption.md) first — a lost password means lost data, permanently.

## Step 7: Mood Values and Daily Schedule tabs (optional)

- **Daily Schedule**: give her a daily routine — when she wakes up, works, winds down. It feeds into her responses and her welcome-back greetings.
- **Mood Values**: fine-tune the mood components. The defaults are sensible; come back here after a few days if you want to adjust her temperament.

## Step 8: Save and say hello

1. **Save Character**. Since *Mira* is a new name, a new file appears in `data/chars/`.
2. Back in the main window, select her in the character dropdown.
3. Say hi. That's it — the memory system is already running.

## What happens next

The interesting parts kick in over days, not minutes:

- **End your first session** by clicking the green **`Start New Session`** button in the sidebar (closing the app just saves your place — it does not archive the session). She'll archive it into a title, summary, keywords, and the first facts about you. Watch the system log or the Memory Browser to see it happen.
- **After a few sessions**, open the Memory Browser and look at her known facts. You'll see things like "User works night shifts" appear on their own, and update when they change.
- **Leave the app idle for a few hours** and come back. Her greeting will reflect the time away, and if her background research found something, she may bring it up when the conversation drifts near the topic.
- **After a week**, the weekly period summary kicks in. Ask her about something from days ago that hasn't been on screen since — she should manage.

If she seems forgetful, the usual suspects are a too-small context window or a weak model; see [Limitations](limitations.md). The Memory Browser's **Search** tab lets you test what a sentence would recall semantically, and `/recall [memory title]` lets you pull a specific memory into chat manually — see [Transparency and Control](transparency-and-control.md).

## Macro cheat sheet

Use these in bios, scenarios, writing guidance and system prompts:

| Macro | Expands to |
|-------|-----------|
| `{{user}}` | The user's name |
| `{{char}}` | The character's name |
| `{{userbio}}` | The user's biography |
| `{{charbio}}` | The character's biography |
| `{{userfacts}}` | The known facts about the user |
| `{{scenario}}` | The active scenario |
| `{{examples}}` | The character's example dialogs |
| `{{mood}}` | A description of the character's current mood |
| `{{selfedit}}` | The character's self-maintained personal notes |

## Tips for a good first character

- **Show, don't stuff.** A short bio with strong voice beats a page of trait lists. "Dry sense of humor, will tease you about your sleep schedule" gives the model more to work with than "friendly, kind, smart, funny".
- **The first message matters more than the bio.** It anchors style, length and tone. Write it exactly the way you want her to talk forever.
- **Let the memory do the work.** Don't paste your life story into her bio — tell her in conversation and watch it become facts. That's the fun part, and it keeps the prompt lean.
- **Start without tools**, then enable them on day two once the personality feels right. It's easier to judge the character before the machinery joins in.
