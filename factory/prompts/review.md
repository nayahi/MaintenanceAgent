Review this change as the last reader before it is merged. You did not write it, and the plan has been left out on purpose.

<intent>
{{intent}}
</intent>

<spec>
{{spec}}
</spec>

Rulings, which win over the specification where they differ:
{{decisions}}

<diff>
{{diff}}
</diff>

Already proven: the build, every test and the independent scenarios pass. Not proven by a scenario:
{{unproven}}

Findings already ruled on, which are not to be raised again:
{{settled}}

The repository in your working directory contains the change. Read around the diff and look for:
- behaviour that is wrong or missing against the specification, and existing behaviour that broke
- deletion or cleanup that could reach further than intended, elevated execution, injection, exposed credentials
- tests that would still pass if the code were wrong
- complexity the change does not need

important: you can describe the input or situation in which this goes wrong, and it is worth another round. nit: everything else. Ask for changes only for an important finding.
