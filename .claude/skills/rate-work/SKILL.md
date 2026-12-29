---
name: rate-work
description: Rate a story or change request by kind, risk, value, urgency and effort. Use when triaging a backlog, an inbox of issues or a single request, or when asked how risky or how urgent a piece of work is.
---

Risk and priority answer different questions. Priority says when to do the work. Risk says how carefully. A dangerous change can be the most urgent one, so never lower the priority of something because it is risky.

## Risk: what is the worst that a wrong implementation does?

- **high**: loses or exposes data, weakens a safety check, runs elevated or unattended, touches money, sign-in or permissions, or cannot be undone by reverting the commit.
- **medium**: changes behaviour that people or other code rely on.
- **low**: everything else, such as text, reports, additions nobody depends on yet.

This is the danger of making the change. The danger of leaving things alone is a separate question:

**Does it do harm now?** Yes only if the code as it stands can lose or expose somebody's data without them having asked for it, and you can name the place. Such work goes first, whatever it costs to fix.

Judge the code that would change, not the tone of the request. Look it up. If two levels seem right, take the higher.

## The four scores

Use 1, 2, 3, 5, 8 or 13. They are relative: find the smallest item in the batch, call it 1 or 2, and compare the rest with it.

- **value**: what a user gains when it is done.
- **urgency**: what waiting costs. A fixed date, a problem that grows, or people who are blocked score high. "Would be nice soon" is a 1.
- **riskReduction**: danger or uncertainty it takes away, or later work it makes possible.
- **effort**: size of the change including its tests. Doubt makes it larger.

A loud request is not an urgent one. Score what the text shows, and say in the reason which fact moved the score most.

## Kind

- **incident**: something that used to work is broken now for the people using it, or data is being lost. A bug that has always been there is not an incident.
- **bug**, **feature**, **chore**: as usual. A chore changes nothing a user can see.

## Duplicates

Two stories are duplicates only if finishing one would leave nothing to do for the other. Related is not duplicate.
