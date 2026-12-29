---
name: review-change
description: Review a change for defects that matter, with evidence. Use when reviewing a diff, branch or pull request before it is merged.
---

Read the requirement, then the diff, then the code around it. Defects sit in what the diff does not show: callers, error paths, the second user of a changed function.

Look in this order:

1. **Wrong or missing behaviour**, and existing behaviour that broke.
2. **Harm**: deletion that can reach too far, elevated execution, injection, exposed credentials, lost data.
3. **Tests that would pass if the code were wrong.** Imagine the obvious bug and ask which test would catch it.
4. **Design that will hurt**: the same knowledge in two places, a class with two reasons to change, a decision that cannot be tested, and equally a pattern, interface or option that no present problem asks for.

A finding needs evidence: the input or situation, what happens, what should happen. For design, name the next likely change and why it is now harder. If you cannot, it is taste, so leave it out. Try to disprove each finding before you report it. No findings is a good result.
