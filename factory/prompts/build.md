{{task}}

{{feedback}}

<intent>
{{intent}}
</intent>

<spec>
{{spec}}
</spec>

<plan>
{{plan}}
</plan>

Rulings, which win over the specification and the plan where they differ:
{{decisions}}

Work test first: write a test that fails for the right reason, make it pass, then tidy up. Follow the style of the code around you. Make the smallest change that meets the requirements, and leave unrelated code alone.

These checks run after you, and all must pass. Run the build and the tests yourself before you finish.
{{gates}}

Existing tests may change only where the specification changes the behaviour they describe. If a test is in your way, the code is wrong. These paths are off limits: {{frozen}}

Independent checks you cannot see follow, so cover the whole specification and not just the examples in it.

In your result: put a finding you believe is mistaken under rebuttals with your evidence, and still do the rest. Put choices you had to make that nobody ruled on under assumptions, with the chosen answer as the first option.
