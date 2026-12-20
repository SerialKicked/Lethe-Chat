# The Memory System

The memory system is the core of Lethe Chat, and the reason the app exists. It is built so a character can carry a real sense of shared history over months: continuity from day to day, callbacks to older conversations, and knowledge of you that grows and stays accurate over time.

## The short version

An LLM has no memory of its own. On every message you send, the model only "knows" whatever fits inside its context window. Once a conversation grows past that limit, anything outside it is simply gone.

Lethe Chat solves this by organizing memory the way a person remembers things:

- **What just happened** is remembered word for word.
- **The last few days** are remembered as clear summaries of each conversation.
- **Weeks and months ago** zoom out into broader strokes ("the week you were moving", "that spring you were stressed about exams").
- **Facts about you** (your job, your pet's name, where you live) are simply *known* all the time — and updated automatically when your life changes.
- **Specific older topics** stay out of the way until they come up again, at which point the relevant conversation comes right back to mind.

Everything is automatic once you start chatting, runs locally, and is completely visible and editable inside the app.

---

## How the pieces fit together

Before getting into the technical details, it helps to understand the three building blocks you will notice as a user: **sessions**, the **multi-tier timeline**, and **known facts** (plus on-demand **topical recall**).

### Sessions: chapters instead of one endless chat

In Lethe Chat, conversations are split into **sessions** — roughly one sitting, one day, or one distinct topic. When you are done with a sitting, you click the green **`Start New Session`** button in the sidebar. (Closing the app simply saves where you left off so you can resume the same session later; archiving happens when you click **`Start New Session`**.)

Ending a session does two things:

1. It archives that conversation and asks the LLM to distill it into clean, structured memory (a summary, key topics, and facts learned about you).
2. It starts a fresh sitting — **without** giving the character amnesia. In the default *FitAll* mode, the app still keeps as much of your previous session(s) verbatim in the live context as will fit, so the conversation picks up smoothly right where you left off.

You do have to make the conscious choice to click **`Start New Session`** from time to time rather than chatting in one infinite thread forever. The status bar at the bottom of the main window helps you time it: its session progress bar measures the raw chat tokens in your current session against your model's context limit, shifting from green to orange (>80%) and red (>90%) when it is time to archive so nothing gets left out of the summary. As explained in [How this compares to other systems](#how-this-compares-to-other-systems) below, that small habit is what keeps the entire memory architecture sharp over months instead of degrading into mush.

### Multi-tier memory: an example over six months

Imagine you have been talking to a character regularly since April, and it is now a Tuesday in October. On any message you send today, here is what the character actually has in mind, layered from closest to furthest:

| Layer | What is in the prompt | Example on a Tuesday in October |
|-------|----------------------|---------------------------------|
| **1. Live chat** | Today's session verbatim, plus whatever still fits from yesterday (*FitAll* mode). | The exact joke you made twenty minutes ago and the movie you talked about last night. |
| **2. Recent sessions** | Chronological summaries of the last few sessions that no longer fit verbatim. | *"Oct 12: Your car failed inspection and you were annoyed about the repair quote."* / *"Oct 10: Late-night talk about old sci-fi books."* |
| **3. Period summaries** | Zoomed-out summaries of older calendar weeks, months, and quarters, with no gaps. | **Late September** (weekly summaries) -> **August & July** (monthly summaries) -> **Q2: April–June** (quarterly summary: *"the spring you finished your exams and adopted Miso"*). |
| **4. Known facts** | Short, always-present facts extracted about you, kept up to date. | *"User works night shifts."* / *"User's cat is called Miso."* / *"User lives in Lyon."* |
| **5. Topical recall** | Older memories pulled in *only* when the current turn makes them relevant. | You ask *"Wait, what was that recipe my sister sent me?"* -> the app pulls in the summary of the specific session back in May where you talked about it. |

Notice what happens as time passes: you never have to choose between remembering today in detail and remembering six months ago at all. Recent history stays sharp, older history compresses smoothly along real calendar boundaries, and specific past conversations can still resurface whenever the topic comes back up.

### Known facts: a living profile of you

Alongside the timeline, Lethe Chat quietly maintains a list of concise, single-sentence **facts** about you extracted from your sessions.

You do not need to curate a giant user bio by hand. Just talk naturally:

- If you mention your cat Miso across several sessions, the character does not store five duplicate notes — it recognizes the same fact and boosts its importance.
- If you move from Paris to Lyon, *"User lives in Lyon"* **supersedes** *"User lives in Paris"* instead of leaving two contradicting statements in the prompt.
- The most important and recent facts stay in the system prompt at all times, within a dedicated budget so they never crowd out the conversation.

Facts also pull double duty as a **lookup index** for older sessions, which brings us to why Lethe Chat's search behaves differently from most AI chat apps.

---

## How this compares to other systems

Most long-term memory implementations for LLMs fall into a few familiar patterns. Lethe Chat deliberately avoids them.

### Sessions vs. rolling auto-compression (compaction at 80%+ context)

Many modern chat apps and agent harnesses let one thread run forever until it hits 80–90% of the context window, then run an automatic compaction pass: summarize the whole history into a block, keep chatting, and when context fills up again, summarize the *already-summarized* block along with the new messages.

That feels hands-free at first, but it has real structural drawbacks:

- **Photocopy of a photocopy:** Every compaction pass re-compresses previous summaries. Details warp, nuance disappears, and small errors get baked in permanently.
- **No sense of time or boundaries:** Yesterday's tangent and three weeks ago get mashed into a single undated blob.
- **Mid-conversation whiplash:** Compaction fires right in the middle of an active exchange, abruptly flattening the conversation you were just having.

Lethe Chat's session model asks a tiny bit more from you — ending a session when a sitting is over — and gives you a much stronger foundation in return:

- **Every session is summarized once, from the raw transcript.** It is never repeatedly re-compressed.
- **Higher tiers are built cleanly on calendar boundaries** (sessions -> weeks -> months -> quarters), not rolled into a single degrading blob. A period summary is only generated once the period closes, and only rebuilt if its source sessions change.
- **Full transparency and repairability:** Because sessions are distinct units, you can inspect, edit, delete, or regenerate any single session's summary without disturbing the rest of your history.
- **Smooth continuity anyway:** Thanks to *FitAll* mode, starting a new session does not cut off the character's short-term memory — the previous session stays in the live chat log until newer messages naturally push it out into Tier 2.

### Summary-level RAG (+ fact two-hop) vs. raw message / chunk RAG

Most apps that add semantic search (RAG) chop raw chat logs into arbitrary chunks or embed individual messages, then compare your latest message against past messages ("sentence vs. sentence").

In practice, message-level RAG is notoriously noisy in chat:

- Individual chat messages are full of pronouns, banter, and half-thoughts (*"yeah maybe Tuesday"*, *"that was wild"*, *"did you end up going?"*). They embed poorly and retrieve even worse.
- When a chunk does match, the model receives a ragged, out-of-context snippet without knowing what led up to it, how it ended, or when it happened.

Lethe Chat searches **past session summaries**, not raw chat fragments — and pairs them with **extracted facts** as a two-hop bridge:

- **Coherent retrieval:** A session summary is a complete, self-contained account of a conversation with clear phrasing, a date, and a title. When RAG retrieves it, the character gets the *whole story* of that session in one compact block instead of three disconnected sentences.
- **Laser-focused lookup via facts (two-hop):** Long summaries cover multiple topics, so a single detail buried in a big session might not score high enough on its own. Comparing your message against short, single-sentence **facts** solves this: your message matches *"User's cat is called Miso"*, and that fact points directly back to the session summary(ies) it came from, pulling the full context into the prompt.
- **Less noise by design:** Queries are rewritten into the third person to match how summaries are written, weak matches are discarded rather than forced in, and roleplay sessions are kept separate from real conversations.

### Layered budgets and lifecycle vs. sliding windows and flat memory lists

- **Plain sliding windows** simply drop older messages off the top. The character forgets everything past the context limit.
- **Flat "saved memory" lists** (where the model appends bullet points to a list forever) grow noisy over time, accumulate contradictions, and eventually eat the prompt or stop fitting.

Lethe Chat gives every tier its own **token budget**, deduplicates and supersedes facts automatically, lets transient insights and research notes **fade** when they stop being relevant, and combines semantic search with classic **keyword lorebooks** for exact names and worldbuilding.

---

## Under the hood

The sections below cover the exact mechanics of the five tiers, topical retrieval, memory life cycle, budgets, and performance trade-offs.

### The five tiers in detail

#### Tier 1 - The live conversation

The current session is in the prompt in full. In *FitAll* mode (the default), the app also keeps as much of the previous sessions verbatim as the context window allows. Only what no longer fits gets handed down to the summary tiers. (You can also switch to *CurrentOnly* mode if you want strict isolation between sessions.)

#### Tier 2 - Session summaries (recent past)

When a session is archived, one structured LLM pass extracts:

- a **title** and a **detailed summary**
- **keywords** (key topics)
- whether it was a **roleplay** session or a "real" conversation
- **facts** learned about the user
- a **relevance score**, meaning how important the session was

The summaries of the most recent sessions that no longer fit in the chat log are placed in the system prompt in chronological order. This gives the character a running diary of the last days or weeks.

#### Tier 3 - Period summaries (earlier history)

Daily sessions pile up fast, and a week of summaries is already a lot of text. So the library builds **meta-summaries** of closed calendar periods:

- **Weeks** (ISO weeks, Monday–Sunday) are built from session summaries.
- **Months** are built from the week summaries inside that month (plus session summaries for partial edge weeks).
- **Quarters** are built from month summaries.

When the prompt is built, history is read *backward in time and gets coarser as it goes*: recent sessions in detail, then a couple of weeks, then a couple of months, then as many quarters as the budget allows. The timeline is filled without gaps, and periods already covered by more detailed tiers are skipped. Each period summary tracks a signature of its source sessions and is only rebuilt when those sources change.

This is what lets a persona say something like *"back in spring, when you were stressed about your exams..."* without that conversation ever having been in context.

#### Tier 4 - Known facts

On top of summaries, the library extracts short, single-sentence **facts** from every session (for example: *"User works night shifts"* or *"User's cat is called Miso"*). Each fact is embedded on its own, and the library:

- **Deduplicates** them: when the same fact comes up again, its reference count and last-seen date update instead of creating a copy.
- **Supersedes** them: *"User lives in Lyon"* can replace an older *"User lives in Paris"*. The old fact is retired from the prompt rather than contradicting the new one, while its links to past sessions remain intact.
- **Ranks** them by how often they come up and how recently (`ReferenceCount` weighted by recency). The top facts are always present in the system prompt (512-token budget by default).

Facts also act as a **retrieval shortcut**, described in [the fact "two-hop" lookup](#the-fact-two-hop-lookup) below.

#### Tier 5 - Topical memories

Everything else — older sessions, lorebook entries, web research results, journal entries, goals, things the character chose to memorize — lives in a searchable memory vault. It is recalled only when the current conversation makes it relevant.

### One format for everything

Every memory, whatever its origin, is stored as the same `MemoryUnit` structure: a name, content, category, priority, insertion behavior, and an embedding. This is why session summaries, lorebook entries, web research, and the character's own notes can all be searched, edited, and browsed the same way, in the same Memory Browser (see [Transparency and Control](transparency-and-control.md)).

---

## Topical Memory: RAG + Keywords

"Topical" memory is about bringing the right thing back at the right moment. Lethe Chat combines two complementary approaches, because each one covers the other's weaknesses: **keyword triggers** for precision, and **semantic search** for recall without the right words.

### Keyword triggers (lorebooks / World Info)

Users who know SillyTavern-style lorebooks will feel at home:

- Each entry has **main and secondary keywords**, combined with **And / Or / Not** logic.
- Matching is whole-word, over a configurable scan depth.
- Entries can have a **trigger chance** (for variety) and a **duration** (how many turns they stay active once triggered).
- Entries can be **sticky** (always present).
- Lorebooks can be attached per character, and SillyTavern World Info files can be imported.

Keywords are predictable, which makes them the right tool for names, places, and anything with a specific word attached.

### Semantic search (RAG)

Keywords fail when the user talks *about* something without naming it. For that, the library uses embeddings:

- A local embedding model (**gte-large**, run through LLamaSharp inside the app) turns each memory into a vector. No external service is involved.
- Vectors are stored in an **HNSW** index (the same family of algorithm used by large vector databases), so search stays fast even with a lot of memories.
- Before searching, the user's message is **rewritten into the third person**, so *"do you remember my sister?"* becomes something closer to how the memory itself is phrased. This noticeably improves matching.
- Only results within a strict similarity threshold are kept, and only a few of them (top 3 by default). Weak or loose matches are discarded rather than forced into the prompt.
- Lorebook entries can **opt in** to semantic search, so they can be triggered without their keywords.

Note: gte-large is English-oriented, so semantic recall is weaker in other languages. Keyword triggers are not affected. See [Limitations](limitations.md).

### The fact "two-hop" lookup

Session summaries cover many topics at once, which makes them hard to match precisely on every minor detail. A long summary that mentions your cat once among ten other subjects may not score well against *"how's my cat doing?"*.

Known facts fix this. The message is first compared to the small, focused fact embeddings. If a fact matches, the library follows its stored source references back to the **session(s) it came from** and brings those in. A tiny, precise embedding opens the door to the full memory, much like a single cue can bring back a whole conversation.

### Roleplay-aware recall

Sessions are tagged as roleplay or not, and the character's brain adjusts recall based on whether you are currently in roleplay. A fictional adventure doesn't bleed into a real conversation about your day, and vice versa.

### Where memories land

Recalled memories are placed carefully so they don't break the flow:

- Retrieved past sessions are inserted a few messages before the end of the conversation, close to where they matter.
- Other recalled memories go either in a "relevant information" part of the system prompt or just above your latest message, depending on how they are configured.

### Seeing it work

The **Search** tab in the Memory Browser lets you type any sentence (with optional third-person conversion) and see exactly what the semantic search would recall. In chat, the `/recall [memory title]` slash command lets you manually pull a specific memory into the conversation by title. See [Transparency and Control](transparency-and-control.md).

<!-- SCREENSHOT: Memory Browser showing memories, facts, or test search results. Save as docs/screenshots/memory-browser.png -->
<p align="center"><img src="screenshots/memory-browser.png" alt="Memory Browser" width="800"/></p>

---

## Memory Life Cycle

A memory system that only ever grows becomes noisy. In Lethe Chat, memories have behaviors and lifespans.

### Insertion modes

Every memory carries an insertion mode that controls when it enters the prompt:

| Mode | Behavior |
|------|----------|
| **Trigger** | Dormant until keywords or semantic search make it relevant. The default for stored knowledge. |
| **Natural** | A fresh insight (such as a research result) that the character is waiting to bring up. It surfaces when the conversation gets close to its topic, then becomes a normal Trigger memory. |
| **NaturalForced** | Like Natural, but brought up on its own after some time and messages, spaced out so it doesn't overwhelm the chat. |
| **UserReturn** | Mentioned once in the "welcome back" message when you return after being away. |
| **None** | Disabled. |

### Natural memories ("eureka" memories)

Natural memories are what let a character say *"Oh, by the way, I looked into that thing you mentioned..."* at the moment the topic comes back, instead of dumping it at the start of the next chat.

They are typically produced by background research tasks (see [The Background Agent](background-agent.md)), but any insight the character is holding on to works this way. Casual openers such as *"what's up?"* also give the character a chance to bring up something it has been waiting to mention.

### Decay and pruning

- Unused Natural insights expire after a while.
- Research results, goals, and reminders **fade** if they are never recalled. Their lifespan grows with their priority and with how often they have been triggered, so important or frequently relevant memories survive much longer.
- Low-priority insights are discarded once used, and higher-priority ones are kept as long-term Trigger memories.
- Adding a memory that is nearly identical to an existing one replaces it instead of creating a duplicate.

The practical effect: the memory vault stays representative of what actually matters to the persona, rather than accumulating an ever-growing pile of stale trivia.

### Future-dated memories

A memory can carry a date in the future and will not surface before that date. This is the basis for reminders and schedule-type features: the character can genuinely "remember" an appointment on the right day, because the memory literally does not exist in its recall set until then.

Combined with the Memory Tools toolset (see [Tools, Skills and Agents](tools-and-skills.md)), this lets the model create its own reminders: *"remind me about the dentist on Thursday"* becomes a future-dated memory the character will bring up on Thursday.

---

## Token budgets

Every tier has its own **token budget**, configurable in the settings (`2,048` for recent sessions, `2,048` for period summaries, and `512` for known facts by default). This is the guarantee that a long history never pushes the conversation itself out of context: each layer can only spend what it was given, and the final trim only ever touches the chat log. You can rebalance the tiers to taste — more room for recent sessions, or more room for long-term facts.

Note that those defaults add up to **6K+ tokens** before live chat or tools even begin. For a full breakdown of context costs, recommended context sizes, and VRAM/model guidance, see [Models, Context & Token Budgets](models-and-context.md).

## What this costs

Archiving a session triggers several LLM passes (summary, fact extraction, and occasionally a period summary). This takes from seconds to minutes depending on your hardware, and the first period-summary pass on a long existing history can take a while. The quality of these passes also depends heavily on the model — modern mid-to-large instruction followers produce far better memories than older or tiny models. See [Models, Context & Token Budgets](models-and-context.md) and [Limitations](limitations.md).
