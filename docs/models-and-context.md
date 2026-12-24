# Models, Context & Token Budgets

Lethe Chat's memory, persona, and agent features are not free in context tokens or model intelligence. Running the app on an underpowered model or a cramped context window will make the whole experience feel worse than it actually is.

This page lays out the real numbers — how much context the app uses before you even say hello, what context size to aim for, what kind of models actually work well today, and how to tune things if your VRAM is tight.

## Where your context actually goes

On every turn, Lethe Chat builds a rich system prompt from your character, your user profile, and all active memory tiers. Using the app's **default budgets** (assuming reasonable bio lengths, not a 3,000-token backstory):

| Prompt layer | Default budget / typical size | Notes |
|---|---|---|
| Base system prompt, character & user bios, scenario, writing style, mood/schedule | ~600 – 1,500 tok | Grows if you write very long bios or attach many sticky lorebook entries. |
| **Recent session summaries** (`SessionReservedTokens`) | up to **2,048 tok** | Chronological summaries of recent past sessions (Tier 2). |
| **Long-term period summaries** (`PeriodSummaryReservedTokens`) | up to **2,048 tok** | Weekly, monthly, and quarterly meta-summaries (Tier 3). |
| **Known user facts** (`CoreFactsTokenBudget`) | up to **512 tok** | Always-on facts extracted about you (Tier 4). |
| **Topical recall** (RAG + triggered lorebooks) | ~500 – 1,500+ tok | Up to 3 retrieved vault/session memories by default, plus any triggered lorebook entries. |
| **Baseline total (chat only, no tools)** | **~6,000+ tok** | *Before* the live conversation or the model's reply is even added. |

Once you enable extra features, that baseline climbs quickly:

- **Native tool calling:** Tool schemas, tool instructions, and active tool results easily add **2,000 – 5,000+ tokens** — and multi-step chains (web search page extracts, file reads, skill loads) can spike much higher during a turn.
- **Reasoning ("thinking") models:** Long thinking blocks consume response tokens, and enabling **Preserve Thinking** keeps recent thinking blocks in context across turns.
- **Group chats:** Every active participant adds their bio to the shared prompt while they're active.

You can see the exact token breakdown in practice at any time: the bottom status bar shows your **Last prompt** total alongside your current session's raw chat size, and the **Full prompt viewer** shows every single layer sent on the last turn. See [Transparency and Control](transparency-and-control.md).

## How much context do you actually need?

Forget marketing claims on model cards — here is what works comfortably in Lethe Chat:

| Context size | What it is good for |
|---|---|
| **10-12K** | **Bare minimum.** Only viable for solo chat *without* tools, and with lowered memory budgets in Settings. |
| **16K** | **Okay for solo chat (no tools).** With default memory budgets, this leaves ~10K tokens for the live conversation. |
| **24–48K+** | **Recommended.** Gives plenty of space to use **tool calling, reasoning models, lorebooks, or group chats**. |
| **48K+** | **Power User.** Full agentic abilities. Make sure to increase the various memory budgets to exploit that space. |

### Fitting larger context into limited VRAM

In local inference, larger context windows consume extra VRAM for the **KV cache**. If you are using managed `llama.cpp`, two launch-profile options in the Model Library make a big difference without changing models:

- **Rebalance the tier budgets** in Settings (for example, lowering `SessionReservedTokens` and `PeriodSummaryReservedTokens` from `2048` to `1024` each immediately recovers 2,048 tokens for live chat).
- **Flash Attention:** Always make sure it's **Auto** or **On** (reduces memory pressure and speeds up long prompts).
- **KV Cache Quantization:** switching from `Full` to **`Q8_0`** (with a quality impact depending on the model's family) often lets you double your usable context window on the same GPU. It is not recommended to use `Q4_0`, however.

## What models actually work well

Lethe Chat is noticeably harder on an LLM than a plain chat window. A good model here has to do four things at once:

1. **Stay in character** across a dense, 6K+ token multi-tier system prompt without sounding robotic or ignoring earlier instructions.
2. **Actually use long context** — picking up a relevant fact or period summary buried in the prompt instead of only reacting to the last two messages.
3. **Produce clean structured output** (JSON / grammar-constrained passes) for session summaries, fact extraction, moods, and journals. Weak models write blurry summaries or extract nonsense facts, which degrades memory over time.
4. **Call tools reliably** (if you use agentic features) without hallucinating arguments or narrating what it "will" do instead of calling the tool.

### What to skip

- **Old models (pre-mid-2025):** Technically, Lethe Chat can connect to Llama 2 or early 2024 fine-tunes. Practically, you should not bother. Older architectures struggle with long structured prompts, produce weaker summaries, and have clunky or broken tool calling compared to current models.
- **"Nano" / tiny models (1B – 4B):** Fine for quick toy tests, too small for Lethe Chat. They lose track of multi-tier context quickly, mangle structured fact extraction, and drift out of persona.
- **Mistral Small 3.x** models can do okay in pure RP, but don't expect them to do proper tool-calling or agentic tasks properly

### What to aim for

Look for **modern (mid-2025 or newer)** models with strong instruction following, genuine 16K–32K+ effective context, and clean tool calling. Concrete examples of the kind of models that shine here:

- **Gemma 4** models (original or solid chat/roleplay derivatives, both dense and MoE work)
- **Qwen 3.x and 4.0** model family (mid-to-large dense sizes or MoE variants)
- Comparable modern 12B – 32B+ dense or MoE models like **Muse Glimmer** or **Inkling 2**

If your hardware limits you to smaller sizes (~8B–12B), pick the newest generation you can run and keep expectations realistic on complex tool chains and very long sessions.

### Quantization rule of thumb

When downloading `.gguf` files:

- **`Q4_K_M` to `Q6_K`** (or modern `IQ4_XS` / dynamic 4–6 bit quants) are the usual sweet spot between VRAM and quality.
- **Avoid extreme 2-bit or tiny 3-bit quants** if you can — they tend to break structured JSON extraction and flatten personality before they look obviously "broken" in casual chat.

### Curated model lists

A maintained list of tested, recommended models lives in the author's [Hugging Face collections](https://huggingface.co/SerialKicked/collections).

*Tip for newcomers:* Those collections link to the original model pages to credit the actual model authors rather than pointing straight at third-party `.gguf` uploads. To grab a `.gguf` file for `llama.cpp`, open any model from the collection and check the **Quantizations** links on the right side of the Hugging Face page (or search that model's name + `GGUF`).
