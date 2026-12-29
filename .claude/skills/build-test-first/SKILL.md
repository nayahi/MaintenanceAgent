---
name: build-test-first
description: Build a change in small steps with the test first and the smallest diff that meets the requirement. Use when implementing a feature or fixing a bug.
---

1. **Red.** Write a test for the next behaviour and see it fail for the right reason. For a bug, that test reproduces it.
2. **Green.** The plainest code that passes.
3. **Tidy.** Only now remove duplication and improve names, with the tests green. Stop when the code you touched is clean: endless polishing is churn.

- Read the code around the change first, and write as it is written.
- Fix the cause. If a workaround is all that is possible, say so in a comment that explains why.
- Touch nothing the task does not need. No extra features, options or handling of cases that cannot happen. Do not reformat.
- If a change is hard, make it easy with a refactoring that changes no behaviour, then make the easy change.
- Before you finish, read your own diff as a reviewer: every line needs a reason.
