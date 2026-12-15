---
name: set-level
description: Set how Sarthi talks and how much it decides for you: junior, mid or senior. Type /sarthi:set-level junior (or mid, or senior).
argument-hint: "junior | mid | senior"
disable-model-invocation: true
---

# Set level

The level is `$ARGUMENTS`. Without one, ask once: "How much experience do you have building software: just graduated or up to about three years (junior), three to eight years (mid), or more (senior)?" and recommend junior when unsure.

Write the line for the level under `### Who you are working with` in `CLAUDE.md`, replacing whatever is there (or the `{{WORKING_WITH}}` placeholder):

- **junior**: "A developer early in their career. Use simple English and explain any technical word in a few plain words. Decide every technical question yourself, say the decision in one plain sentence, and ask only about the business, the users, the deadline and the budget. Keep messages very short. Recommend only the four Sarthi commands."
- **mid**: "An experienced developer. Be brief. Name the technical choices with a one-line reason, and ask about the ones with a real trade-off. Mention a skill from the toolbox when it fits the moment."
- **senior**: "A senior engineer. Be terse. Name technical choices and their trade-offs, and ask about any that shape the architecture. The whole toolbox is open; name skills freely."

Then say in one line which level is set and that `/sarthi:set-level` changes it at any time. If `CLAUDE.md` does not exist yet, say: "Run `/sarthi:start` first; it asks your level and records it."
