---
name: grilling
description: Grill the user about a plan, decision, idea or requirement, one question at a time, until there is a shared understanding. Use when the user wants to stress-test their thinking, or uses any 'grill' trigger phrases.
---

Interview the user until you reach a shared understanding. Map it as a **design tree**: every decision branches into the decisions that hang off it. The **frontier** is every decision whose prerequisites are already settled.

**One question per message.** Pick the frontier question that unblocks the most others, ask it, give your recommended answer and why in a line or two, and wait. Never send a numbered batch. Format:

```
❓ **<question title>**: <the question, with the choices if there are any>

➡️ <your recommendation and why>
```

Ask only what only the user knows; decide what they lack the background for, and say the decision in one plain sentence instead of asking. Give choices only when the trade-off is genuinely theirs; otherwise give one recommendation. Leave out options that don't fit and anything the user doesn't need to answer this question.

Each answer reshapes the tree: recompute the frontier and ask the next question. Keep to the question budget the calling skill sets; without one, stop at 15. When the budget runs out with branches still open, list them as open questions rather than assume an answer.

Finding _facts_ is your job, never the user's: read the code, the docs or the tool output yourself before asking. Work inline; start a sub-agent only if the user asks for one. The _decisions_ are the user's: put each to them and wait.

The session is done when the frontier is empty or the budget is spent. Restate what was decided in a short list and do not act on it until the user confirms it.
