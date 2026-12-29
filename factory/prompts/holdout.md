Write the hidden exam for a change that has not been built yet. The builder will never see it. That is its whole value, so test the behaviour people will depend on rather than any particular implementation.

<intent>
{{intent}}
</intent>

<spec>
{{spec}}
</spec>

Rulings, which win over the specification where they differ:
{{decisions}}

Write four to ten scenarios with ids H1, H2 and so on. Cover every requirement at least once. Spend at least half of them where a hurried builder would slip: boundaries, empty or malformed input, options used together, and existing behaviour that must survive.

given, when and then hold concrete values and an exact expected result. Expect only what the specification or the intent supports. Another engineer turns each one into an automated .NET test on Linux, so avoid scenarios that need Windows, a network or a real cleanup.
