---
id: ae3ceb7b
type: Guide
title: Lifecycle Overview
description: The one installed lifecycle (Dev), when it applies, the invariants every story keeps, and how stories, docs and work outside a story connect.
tags: [lifecycle, dev, workflow, stories, harness]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:47:52Z }
---

# Implementation Harness — Lifecycle Overview

_Every story runs through the Dev lifecycle, the only lifecycle installed here; a change made outside a story follows the docs-alignment rule in `CLAUDE.md`._

Commands are written with Claude Code's `/` skill prefix. See
`../04 AI Coding Tool Compatibility.md` for where the harness files live.

---

## The installed lifecycle

| Lifecycle | Orchestrator | Phases                                                               |
| --------- | ------------ | -------------------------------------------------------------------- |
| **Dev**   | `/dev`       | Context → Ceremony → Plan → Implement → Test → Document → Completion |

`/dev` runs the phases in order. Inside a phase, `/dev` runs its own checks and keeps
going. Each phase ends with two stops: the sign-off, then the commit the developer runs.
Context has no commit of its own. Individual phase commands
(`/dev plan`, `/dev test`, …) run one stage or resume a story mid-flow.

Design, Evolve (skill improvement) and Architecture audits (`/war`, `/where-we-are`) are
not installed in this repository. A new `/implementation-harness launch` can add them.

---

## When to use it

| Situation                                        | Use                                                        |
| ------------------------------------------------ | ---------------------------------------------------------- |
| Any story — feature, bug fix, chore              | `/dev`                                                     |
| A change made in plain chat, outside a story     | Verify it, then have `@docs-writer` align the docs (`CLAUDE.md`, "work outside a story") |
| Something about the harness itself should change | `/implementation-harness patch harvest`                    |

---

## Cross-lifecycle invariants

- Dev reuses the authorization given when the story starts across routine phase transitions; unresolved material decisions still go to the developer.
- No code is written until the plan is approved; a non-trivial plan also passes an architecture audit first.
- Documentation is mandatory, and a story is complete only when `/dev complete` has archived it and said so.
- Architecture deviations approved at plan time are tracked through to the Document phase.

→ See `../03 Engineer Role.md` for how engineers and AI divide responsibility.

---

## How work flows

```mermaid
flowchart LR
    REQ(["Request"]):::context
    CHAT(["Change in plain chat"]):::context

    subgraph DEV ["Dev lifecycle"]
        direction LR
        V0["Context\nintent"]:::required --> VC["Ceremony\nbranch"]:::required --> V1["Plan\n+ arch audit"]:::required --> V2["Implement\nstep by step"]:::required --> V3["Test\n+ review"]:::required --> V4["Document\n+ deviations"]:::required --> V5["Completion\narchive + PR text"]:::required
    end

    DOCS["Permanent docs\nHLD · LLD · Engineering Guide"]:::context
    DW["@docs-writer"]:::context

    REQ --> V0
    V4 -->|"updates"| DOCS
    CHAT -->|"after the change"| DW -->|"aligns"| DOCS

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

---

→ `01 Dev Lifecycle.md` — Context → Ceremony → Plan → Implement → Test → Document → Completion  
→ `05 Documents Flow.md` — how docs are born, graduate, and reach their permanent home
