Write the specification for this change.

<intent>
{{intent}}
</intent>

Decisions that bind you:
{{decisions}}

Requirements get ids R1, R2 and so on. Each states one behaviour that can be observed from outside the code, precisely enough that two people would agree whether it holds: exact inputs, outputs, messages and exit codes where they matter. Include what must stay as it is when this change could plausibly break it. Leave out how to build it.

Ask for the smallest change that fully meets the intent. Put tempting extras under outOfScope.

concerns: conflicts you found, such as an intent that contradicts CLAUDE.md.

questions: choices that the intent leaves open and that would change a requirement, each with realistic options. Write the requirements using the answer you recommend; the ruling is added to the specification afterwards and wins where they differ.
