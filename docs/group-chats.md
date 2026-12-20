# Group Chats

Group chat puts several characters in one conversation — with you, and with each other. It is built around a simple idea: **one main chat, with guests**. You can turn it on and off at will, and the main character's story continues either way.

<!-- SCREENSHOT: Group chat in action with multiple characters participating. Save as docs/screenshots/group-chat.png -->
<p align="center"><img src="screenshots/group-chat.png" alt="Group chat in Lethe Chat" width="800"/></p>

## How it works: one main chat, guests welcome

A group is not a separate entity. It is your current character's chat, with other characters invited in:

- The **current character becomes the primary persona**. She owns the shared chat log, the session history, the memory processing, and the agent system. Everything that happens in the group lands in *her* story.
- Other characters join as **secondary personas**. They share the conversation but bring their own brains: their own memories, their own mood, their own lorebooks.
- Toggle group mode on with the **group chat checkbox**, then tick members in the group member list. Toggle it off, and you're instantly back to a one-on-one chat with the primary character — the shared history stays with her, nothing is lost or split.
- A **speaker dropdown** lets you pick who talks next at any time, overriding whatever the turn system decided.

Because joining and leaving is this cheap, group mode works well as a temporary thing: invite a second character for a scene, then go back to normal.

## Text completion vs. chat completion

Let's be honest: **group chat is the one feature where text completion is king.**

### Text completion (the natural home)

In text completion mode (KoboldCpp, or llama.cpp in completion mode), the model isn't playing "the assistant" — it's continuing a transcript. That is exactly what a group chat is:

- Messages are formatted with speaker name prefixes, so the model sees a conversation between people, not a user/assistant dialogue.
- **Per-name stop sequences** cut the generation the moment another character starts talking, so turns hand off cleanly.
- The model naturally writes whoever should speak next — including characters talking *to each other* — and the app just lets them.

### Chat completion (works, with a shim)

Chat completion APIs assume a single assistant identity, which fights the multi-speaker format. Lethe Chat bridges this with the **group instruct format adapter** (on by default): the transcript is rewritten into alternating roles so that the character currently speaking is always "the assistant" and everyone else is "the user". Each character still gets her own persona, memories and voice in the prompt.

It works, but it's a shim over a single-speaker format. If group chat is a priority for you, text completion is the better experience. Either way:

- **Use a dedicated group system prompt.** Telling the model explicitly that it plays several characters in one scene helps a lot.
- **Not all models play ball.** Thinking models in particular need to be set up properly for group mode.

## Choosing who talks next

Four turn-taking modes, set in the app settings:

| Mode | Behavior |
|------|----------|
| **Manual** | Nobody replies unless you pick them in the speaker dropdown. Full control. |
| **Name Detection** | Characters mentioned by name in your message reply, in the order you mentioned them. |
| **Round Robin** | Everyone gets a turn, in order. |
| **LLM Selection** | The model itself decides who should speak next. |

### LLM Selection, under the hood

This is the interesting one. After your message, a separate, small LLM pass runs:

1. It is shown the last few messages of the conversation plus your new message, and the list of participants (including you — it can decide it's *your* turn and stay silent).
2. It answers with a short reasoning and its pick, constrained by a grammar so the answer is machine-readable.
3. The previous speaker is excluded from the candidates, so nobody talks to themselves.
4. If the pick fails or comes back invalid, it falls back to name detection.

On llama.cpp, the KV cache state is saved before this pass and restored after, so the "who speaks next" analysis never pollutes the actual conversation context.

### Keeping it from spiraling

Whichever automatic mode you use, the **auto-response limit** (2 by default) caps how many character replies can happen in a row before it's your turn again. Without it, two characters could talk to each other forever while you watch. (Round Robin is the exception: it completes the full round.)

## Memory in groups

- The **primary persona** owns the shared history: sessions, summaries, period summaries, and facts extracted from the group conversation all go into her memory.
- **Secondary personas keep their own brains**: their own known facts, their own mood, their own recalled memories shape their replies.
- An optional setting, **commit group sessions to secondary personas' history** (off by default), also writes group sessions involving a secondary into *her* own history. Turn it on if you want a character to remember the group adventure when you later chat with her one-on-one; leave it off to keep her solo timeline clean.

## Group macros

In system prompts and writing guidance for group scenes:

| Macro | Expands to |
|-------|-----------|
| `{{group}}` | Bios of all participants, current speaker first, marked as "this is you" |
| `{{mgroup}}` | Same list, primary persona first |
| `{{char}}` / `{{charbio}}` | The **current speaker** (per-turn) |
| `{{mchar}}` / `{{mcharbio}}` | The **primary** persona specifically |
| `{{userfacts}}` | Known facts (only expands for the primary persona) |

Each character's bio matters more than usual here: it's the only thing distinguishing her from the other participants in the shared prompt, so give group members distinct voices.

## Tips

- **Keep the cast small.** Two or three characters plus you is the sweet spot. Every extra participant adds bios to the prompt and competes for turns.
- **Distinct voices survive, similar ones blur.** Characters with clearly different speaking styles stay separate; three gentle fantasy companions will merge into one.
- **Name Detection is the reliable default** on weaker models; **LLM Selection** is the most natural on good ones.
- **Model quality matters even more than in solo chat.** Playing several distinct people at once is harder than playing one.
