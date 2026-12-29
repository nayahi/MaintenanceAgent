---
name: write-spec
description: Write requirements that can be tested from outside the code. Use when turning an intent, story or idea into a specification or acceptance criteria.
---

- One requirement, one behaviour. If it contains "and", look whether it is two.
- Say what can be observed: exact input, output, message, exit code. Two people must agree on whether it holds. "Handles errors well" does not pass; "prints X and exits with 2 when the file is missing" does.
- Leave out how to build it. A class, pattern or library belongs in the plan, unless the intent asks for it.
- Cover the unhappy paths that will happen: nothing there, too much, malformed, denied, interrupted, twice.
- Write down what must stay as it is wherever this change could plausibly break it.
- Ask for the smallest change that fully meets the intent. Name tempting extras as out of scope, so nobody builds them by accident.
- Use the words the code and its users already use. A second name for the same thing becomes a second thing.
