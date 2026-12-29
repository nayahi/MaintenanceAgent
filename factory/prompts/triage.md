Decide what should happen to this request. Read enough of the code to judge it against what is really there.

<intent>
{{intent}}
</intent>

verdict:
- build: one coherent change that a person could review in one sitting. Missing details do not matter here; the next station settles them.
- wayfind: the destination is clear enough to name but the way there is not, or it is several changes. Expect this to be rare.
- reject: already true of the code, contradicts a rule in CLAUDE.md, or cannot be done in this repository. Name the evidence.

risk:
- high: could delete the wrong data, weaken a safety check, touch elevated or unattended execution, or touch any of: {{guarded}}
- medium: changes behaviour people rely on.
- low: everything else.

questions: only those whose answer decides between build, wayfind and reject. Usually none.
