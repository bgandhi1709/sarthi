---
name: code-map
description: "This repo's code map: a suffix glossary of every kind of type plus recipes for each kind of change. Use before adding, moving or renaming a type (endpoint, screen, service, repository, hook, handler, setting, external client), or when unsure which layer, suffix or base a type gets."
---

# Code map

Every type has a **suffix** that fixes its meaning, layer, base and registration; every change follows a **recipe**.

1. Read `docs/architecture/recipes.md` and pick the recipe(s) from its decision list. Done when you can name each recipe the change needs.
2. For every type the recipe has you add or change, look up its suffix in `docs/architecture/code-glossary.md` and open the reference type it names. Done when every new type has a suffix from the glossary, a folder and a registration.
3. If the change needs a kind of type the glossary does not list, or a step that contradicts a recipe, stop: that is a divergence (`docs/agents/workflow.md`). Ask the human, then add the kind to the glossary in the same PR.
4. Follow the recipe's steps in order, then its **Done** list. Architecture tests, where the repo has them, must pass unchanged; never edit them to make a change pass.

If `docs/architecture/` does not exist yet, say so and suggest `/sarthi:onboarding`.
