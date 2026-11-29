---
id: 4871e58d
type: Guide
title: Documents Flow
description: How documentation is born in a story folder, which outcomes graduate to HLD, LLD, the Engineering Guide or the README, and what stays behind.
tags: [documentation, lifecycle, stories, graduation, hld, lld]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
---

# Documents Flow

_Delivery docs start in a story folder; only settled outcomes graduate to the permanent docs._

---

## The pipeline

```mermaid
flowchart LR
    T(["Story"]):::context

    subgraph STORIES ["Stories/[DEV-…] name/ — working directory"]
        direction TB
        IMPL["impl/\n0-intent.md · 1-plan.md · 2-report.md · stat.json"]:::required
    end

    subgraph PERMANENT ["Permanent docs/ — accumulates over time"]
        direction TB
        HLD["Target Architecture (HLD)\ndesign intent"]:::context
        LLD["System Architecture (LLD)\ncurrent implementation"]:::context
        EG["Engineering Guide\nconventions and procedures"]:::context
        README["README.md\nlocal quickstart"]:::context
    end

    T --> STORIES
    IMPL -->|"/dev document\narch deviations"| HLD
    IMPL -->|"/dev document\ncomponent detail"| LLD
    IMPL -->|"/dev document\nconventions · procedures"| EG
    IMPL -->|"/dev document\nrun · test · config"| README

    classDef context fill:#e2e8f0,stroke:#475569,color:#0f172a
    classDef required fill:#dbeafe,stroke:#1d4ed8,color:#172554
```

Work done in plain chat, outside a story, reaches the same permanent docs through
`@docs-writer` once the change is done (`CLAUDE.md`, "work outside a story"). It has no
story folder, so nothing graduates from one.

---

## Graduation rules

| Lifecycle phase                  | Produces                                                      | Lives in                                         | Mutability                                            |
| -------------------------------- | ------------------------------------------------------------- | ------------------------------------------------ | ----------------------------------------------------- |
| `/dev context`                   | `0-intent.md`                                                 | `Stories/[DEV-…] name/impl/`                     | Confirmed proto-spec — open questions may be appended |
| `/dev plan`                      | `1-plan.md`                                                   | `Stories/[DEV-…] name/impl/`                     | Immutable after approval                              |
| `/dev context`                   | `2-report.md` (skeleton)                                      | `Stories/[DEV-…] name/impl/`                     | Living through the story                              |
| `/dev implement`                 | Code commits                                                  | Codebase                                         | —                                                     |
| `/dev document`                  | LLD updates                                                   | `System Architecture (LLD)/`                     | Living                                                |
| `/dev document`                  | Engineering Guide entries                                     | `Engineering Guide/`                             | Living                                                |
| `/dev document`                  | README updates (recorded in `2-report.md`; no graph edge)     | `README.md`                                      | Living                                                |
| `/dev document` (deviation path) | Container or overview updates within the active version       | `Target Architecture (HLD)/<active>/`            | Living                                                |
| `/dev complete` (archive)        | Full story folder                                             | `Stories/archive/`                               | Archived — no further edits                           |

---

## Lifecycle of a doc

**Creation** — delivery docs are born in `Stories/[DEV-…] name/` (ASCII folder names only) as working drafts. No doc goes directly to HLD, LLD, or the Engineering Guide from a story without passing through `/dev document`.

**Graduation** — content graduates during `/dev document`. Only settled outcomes graduate — rationale, comparisons, and open questions stay in the story. Where a change lands is decided by the tiers in `../Documentation/02 Structure.md`; the Document stage records that decision per doc in the report's `## Documentation` table before `@docs-writer` writes anything.

**Update** — permanent docs (HLD, LLD, Engineering Guide) are updated by later stories, not by reopening the original story.

**Supersession** — HLD is versioned. Creating a new version is a human and business decision — the lifecycle never creates one automatically. When the team decides to cut a new version, the old version folder is kept as history and the README router points to the new active version. In-progress deviations always land in the current active version.

**Archival** — `/dev complete` archives a story after doc consistency review, evidence-backed terminal resolutions in the single Review Findings ledger, and passing required acceptance/checks. The archived folder keeps its original ASCII name (`[DEV-…] name`); done status lives in the report, not the folder name. Routine LLD lag is a doc-update task; deviation auditing compares implementation to HLD only. Archived stories are read-only references. One exception: an OG frontmatter migration (`docs/.og/cli.mjs migrate`, or a writer filling `description`/`tags` it reported) may edit the frontmatter of archived story files. It never changes their body.

**Navigation** — `index.md` files are navigation, not docs. A bundle root's `index.md` carries only `okf_version: '0.2'`; every other `index.md` has no frontmatter. Writers keep their bullets current whenever they add, rename, move or remove a doc. Overview prose lives in `00 Overview.md`. The operational graph never indexes or writes an `index.md` or `log.md`.

---

## What does NOT graduate

| Content type                          | Stays in                                    |
| ------------------------------------- | ------------------------------------------- |
| Rationale, trade-offs, rejected ideas | `Stories/[DEV-…] name/impl/1-plan.md`       |
| Open questions                        | `Stories/[DEV-…] name/impl/0-intent.md`     |
| Implementation notes, findings, debt  | `Stories/[DEV-…] name/impl/2-report.md`     |
