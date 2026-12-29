---
name: design-code
description: Choose the design for a change, including design patterns, SOLID and DRY, from the problem at hand. Use when planning, writing or reviewing C# code, or when asked whether a pattern fits or a design is too complicated.
---

Good design here means that the next change is easy. Start with the simplest code that meets the requirement, then answer the pressures that are really there. A pattern is the answer to a pressure you can point at in this change or in the code as it stands. "We might need it" is not a pressure.

## From problem to pattern

| What you can point at | Consider | Simpler, try first |
| --- | --- | --- |
| The same switch or if-chain on a kind appears in a second place, or cases are added often | Strategy, or a dictionary of functions | One switch expression |
| New capabilities keep arriving with the same shape | Plugin: an interface, registered in dependency injection and listed by a factory | A list of delegates |
| A foreign API's shape or vocabulary leaks into your code | Adapter that speaks your types | One method that converts |
| Callers repeat the same several calls in the same order | Facade | One method |
| Something must be added around an operation: retry, cache, log | Decorator, or HTTP message handler | A line at the one place that calls it |
| Creating an object needs a decision or several steps | Factory method | `new` |
| Behaviour depends on a status, with rules about moving between statuses | State, or a transition table in one place | An enum and one switch |
| Work must be queued, repeated, undone or recorded | Command | A method call |
| One algorithm, whose steps differ | A function parameter | A function parameter; avoid Template Method, it needs inheritance |
| Several parts react to one event without knowing each other | Observer, `IObservable`, events | Call them directly |
| Related values travel together, or a primitive has rules | A record that checks itself | A parameter |
| Reading a data store is mixed with decisions | Repository, or pass the data in | Load, decide, save as three steps |

Avoid Singleton with global access, Service Locator, and base classes made to share code. Dependency injection and composition cover them.

## SOLID, as signs

- **S**: you need "and" to say what the class does, or two different kinds of request would change it. Split along the reasons for change, not by size.
- **O**: adding a case means editing code that already worked in several places. Give the variation one home.
- **L**: a subtype throws "not supported", or callers check which subtype they have. It is not a subtype.
- **I**: an implementer leaves members empty. Split the interface by who calls it.
- **D**: a decision cannot be tested without the network, clock or disk. Pass that in. Do not add an interface for a class that has one implementation and can be used as it is in a test.

## DRY is about knowledge

Each rule, format and constant has one home. Search before you write: the helper may exist. Two pieces of code that look alike but change for different reasons are not duplicates. Merging them is worse than repeating them. Extract when the same knowledge has two homes that must change together, or at the third copy of the same steps.

## Keep it plain

- Decisions in pure functions, effects at the edge.
- Immutable records for data, narrow visibility, nullable reference types honoured.
- Exceptions for what the caller cannot expect, values for what it can.
- Names say what, comments say why.
- `async` all the way, with the cancellation token passed on.
- No option, layer, parameter or interface without a use today. Refactor only what this change needs; do it first and separately.

## In a plan or a review

For each real design choice state the problem, the pattern or "none", why, and the simpler option with the reason it is not enough. "None" is the usual and respectable answer. A pattern without a problem is a defect, and so is a problem that is solved in three places.
