---
name: decide-well
description: Decide an open question about a change and record why. Use when a specification, plan or review leaves a choice open and somebody has to rule on it.
---

- Look at the code first. Many questions are facts in disguise.
- Prefer, in this order: what the intent asks for, what the code base already does, what is easiest to undo, what is smaller.
- Spend thought in proportion to how hard it is to go back. Decide what can be undone quickly. For what cannot, look for a version that can: behind an option, off by default, as a preview.
- Say what would have to be true for the losing option to win. If you cannot, you have not understood it yet.
- Confidence is a probability, not a tone. Of ten rulings at 0.7, three should turn out wrong.
- Give the reason and the consequence, so that a later reader can tell whether the ruling still holds.
