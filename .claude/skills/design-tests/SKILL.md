---
name: design-tests
description: Choose test cases that find defects and write tests that survive refactoring. Use when writing scenarios, acceptance tests, unit tests or an independent check of finished code.
---

## Choosing cases

- **Classes and edges.** Split each input into groups that should behave alike. Take one from each group, then the values on both sides of every border: empty, one, the limit, one past it.
- **Combinations** of options that are usually tested alone.
- **What must survive.** Existing behaviour next to the change breaks more often than the new behaviour.
- **Failure.** Each thing that can be missing, late, refused or malformed.
- Expect only what the specification supports, with concrete values. A test that asserts a guess is a false alarm later.

## Writing them

- Test behaviour through the surface callers use. A test that names private steps fails on every refactoring and proves nothing.
- One reason to fail, and a name that says what broke.
- See it fail first. A test that cannot fail is worse than none, because it is counted.
- Replace only what is slow, random or outside the process: clock, network, file system, other programs. Use real objects for the rest.
- No sleeping, no dependence on order, machine, culture or time zone.
