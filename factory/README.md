# The software factory

Write down what you want. The factory works out a specification, builds it, tries to prove it wrong, reviews it and merges it. It answers its own questions on the way and writes down every answer.

```mermaid
flowchart LR
    I[Intent] --> T{Triage}
    T -->|vague or large| W[Wayfind: map, decide, split] --> I
    T -->|clear| S[Spec] --> H[Hidden scenarios] --> P[Plan] --> B[Build]
    B --> G{Gates}
    G -->|fail| B
    G -->|pass| E{Exam on the hidden scenarios}
    E -->|fail| B
    E -->|pass| R{Review}
    R -->|findings| B
    R -->|approve| M[Merge] --> L[Daily release] --> O[Observe] --> I
    S & P & W -.questions.-> D[Decision Desk]
```

Two rules shape the rest:

- **Models propose, code decides.** Every stage returns typed JSON. Whether work may continue is settled by C# in `src/SoftwareFactory`, never by a model saying it is finished.
- **Nothing waits for a person.** A question goes to the Decision Desk. An item that cannot continue is parked with its reason, and the next one starts.

## Use it on your machine

You need git, the .NET 8 SDK and [Claude Code](https://code.claude.com/docs), signed in. On Linux you also need `bubblewrap` and `socat`, which Claude Code uses to shut the agents in.

```powershell
dotnet run --project factory/src/SoftwareFactory -- check
dotnet run --project factory/src/SoftwareFactory -- run factory/intents/my-idea.md --merge
dotnet run --project factory/src/SoftwareFactory -- report
```

An intent is a Markdown file: a title, then what you want and why. Leave the how open. `--merge` brings the result into your current branch; without it you get a branch to look at.

## Use it on GitHub

1. Merge the workflows to the default branch.
2. In **Settings > Secrets and variables > Actions**, add the secret `ANTHROPIC_API_KEY`.
3. In **Settings > Actions > General**, tick **Allow GitHub Actions to create and approve pull requests**.
4. In the same place as step 2, add the repository variable `FACTORY_ENABLED` with the value `true`.
5. Run the **Factory** workflow once. It creates the labels.

From then on, put the label `factory:ready` on an issue. The factory starts at once, and also looks at the queue every four hours. Set `FACTORY_ENABLED` to `false` to stop it.

| Workflow | When | What it does |
| --- | --- | --- |
| `ci.yml` | pull requests, pushes | Builds and tests. Uses no secrets. |
| `factory.yml` | label, every 4 hours | Takes up to three issues from `factory:ready` to merged. |
| `release.yml` | daily, if something changed | Tests and starts the program on Windows, then publishes a prerelease with checksum and provenance. |
| `factory-observe.yml` | CI or release fails on merged code | Files the failure as the next issue. |
| `factory-retro.yml` | weekly | Studies the run records and proposes changes to the factory. |

## Who decides

| Decision | Decided by |
| --- | --- |
| Open questions in a spec, plan or map | Opus. If it is less than 70% sure, or the choice cannot be undone, Fable decides. |
| Builder and reviewer disagree | The Decision Desk, once. The ruling binds both. |
| May this continue, may this merge | Code: the gates, the exam, the reviews |
| Credentials, payments, legal commitments, irreversible acts outside the repository | A person, but only if both judges agree that it is one of these |
| Changes to the factory itself | A person. The factory cannot edit `factory/`, `.github/` or `.claude/`. |
| Installing a release | A person. This program deletes files on a real machine. |

## What stops bad work

- **Gates** (`Gates.cs`): paths nobody may touch, credentials in the diff, deleted or skipped tests, silenced warnings, size, then build, tests and known vulnerable packages.
- **Exam** (`HoldoutExam.cs`): scenarios written before the code by a session that builds nothing. The builder only hears which requirement misbehaves. The verifier's own "it passes" is ignored unless the factory's test run agrees, and an exam that could not check enough parks the item.
- **Review**: a fresh session. Changes to guarded paths get a second reviewer from a different model.
- **Brakes** (`policy.json`): each rejection brings a stronger builder, the fourth brings a new plan, the seventh parks the item. An item may spend $20 at API list price.

## Change it

Everything you would want to tune is in [`policy.json`](policy.json) and [`prompts/`](prompts). Each run leaves its intent, spec, plan, decisions, scenarios and costs in `factory/ledger/<item>/`.

To use it in another repository, copy `factory/` and the workflows, then change `gates`, `holdouts` and `paths` in the policy. The exam assumes .NET and a TRX test report.

## Limits

- Claude Code confines the agents to their worktree, but `dotnet test` runs code an agent wrote with the rights of the user who started the factory. Use the GitHub runner, a container or a spare machine when you do not trust the input.
- Only issues written by people with write access are used, because issue text becomes instructions.
- One item at a time, on purpose: no two items can break each other.

## Credits

The mapping stage follows the idea of Matt Pocock's [`wayfinder`](https://github.com/mattpocock/skills) skill, with one difference: there the open decisions are taken with a person, here by the Decision Desk. Hidden scenarios come from [StrongDM's factory](https://factory.strongdm.ai/).
