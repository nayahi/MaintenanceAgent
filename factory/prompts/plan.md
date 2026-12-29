Plan how to build this.

<intent>
{{intent}}
</intent>

<spec>
{{spec}}
</spec>

Rulings, which win over the specification where they differ:
{{decisions}}

{{evidence}}

Previous plan, if any:
{{plan}}

approach: the design in a few sentences, naming the types and files it touches and the existing code it reuses. If a small refactoring makes the change easy, that comes first.
rejected: the alternatives you considered and why each lost.
risks: what this could break, and how the tests would show it.
slices: one slice unless there are really separate steps. Each is a vertical slice that builds, has tests and can be committed on its own.
questions: only design choices that are hard to change later.

These paths cannot be changed by this work: {{frozen}}
