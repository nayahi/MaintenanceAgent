---
name: factory
description: Hand work to this repository's software factory, or explain what it did. Use when asked to queue, file or build an idea with the factory, to see why an item was parked, or to report on factory runs.
---

The factory turns an intent into a tested, reviewed commit without asking anyone. `factory/README.md` explains it.

## File an intent

Write `factory/intents/<short-name>.md`: a `# title`, then what the person wants and why, in their words. Say what is known and what must not happen. Leave open what they left open: the factory decides those points and records its reasons, while a guess from you would look like their wish.

Then either

- run it here: `dotnet run --project factory/src/SoftwareFactory -- run factory/intents/<short-name>.md`, which takes from ten minutes to an hour and costs a few dollars, or
- queue it: open a GitHub issue with the same text and the label `factory:inbox`. The factory rates its risk and priority first. With `factory:ready` it skips the rating.

Add `--merge` only if the person asked for the result on their branch.

## Explain a run

- `dotnet run --project factory/src/SoftwareFactory -- report` lists every run.
- `factory/ledger/<item>/` holds finished items and `.factory/unfinished/` the parked ones. Start with `report.md`.
- To retry a parked item, fix the reason first. If the intent was unclear, rewrite it. If a gate or prompt was wrong, that is a change to the factory, made by a person or with them.
