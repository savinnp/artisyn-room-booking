---
id: 25c349bd
type: Guide
title: Documentation Structure
description: The four documentation tiers, what each holds, and the folder layout of HLD, LLD, Engineering Guide and Stories in this repository.
tags: [documentation, structure, hld, lld, stories, tiers]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:05:00Z }
---

# Documentation Structure

_The four-tier model: what each tier is for and what lives where._

---

## Mental model

```
docs/
  Target Architecture (HLD)/   ← WHY and WHAT we are designing toward
  System Architecture (LLD)/   ← WHAT is currently built and HOW it works
  Engineering Guide/           ← HOW to operate and develop
  Stories/                     ← Working folder (per-story, transient)
```

| Tier                          | Nature                       | Answers                                                                                    |
| ----------------------------- | ---------------------------- | ------------------------------------------------------------------------------------------ |
| **Target Architecture (HLD)** | Aspirational — design intent | Why is the system designed this way? What are we building toward?                          |
| **System Architecture (LLD)** | Descriptive — current state  | How does this actually work today? What are the component details?                         |
| **Engineering Guide**         | Procedural — how to operate  | How do I set up, deploy, debug? What are the team conventions?                             |
| **Stories**                   | Transient — delivery process | What did we decide, why, and what was built? (No length limit — archived after completion) |

Length budgets per tier live in `docs/Engineering Guide/Documentation/01 Principles.md`.

→ For how docs are produced and graduate to their permanent tier, see `Lifecycles/05 Documents Flow.md`.  
→ For the certainty principle (HLD/LLD contain only settled outcomes), see `docs/Engineering Guide/Documentation/01 Principles.md`.

---

## Structure per tier

**Target Architecture (HLD):**

```
docs/Target Architecture (HLD)/
  README.md                          ← router: "Active version: <v>" (see format below)
  index.md                           ← bundle navigation (OKF)
  <Version>/
    System Overview.md               ← container list, data flows (Mermaid), tech stack
    System Sizing.md                 ← capacity targets, scale assumptions, growth envelope
    Containers/
      <Name>.md                      ← one file per container (no numeric prefix)
```

No `Non-Functional Concerns/` folder and no `WAR/` audits: this project selected no
Well-Architected framework, so it has no NFR pillar documents.

`README.md` format — router only, no content:

```markdown
# Target Architecture

**Active version:** [<Version>](./<Version>/System Overview.md)

| Version | Status     | Notes                  |
| ------- | ---------- | ---------------------- |
| <v2>    | Active     | <one-line description> |
| <v1>    | Superseded | <one-line description> |
```

No numeric prefixes inside a version. The entries have fixed names — prefixes add noise without value. `System Sizing.md` is required, not optional.

**System Architecture (LLD):**

```
docs/System Architecture (LLD)/
  README.md                          ← component registry: one row per doc
  index.md                           ← bundle navigation (OKF)
  <Container>/
    index.md                         ← section navigation
    00 Overview.md                   ← component view, responsibilities, key decisions
    <Component>.md                   ← one doc per component, named after it
    Principles and Patterns.md       ← shared patterns, only where they exist
```

**LLD mirrors HLD.** Container names in LLD folders match HLD container names exactly. A gap between HLD containers and LLD folders is a delivery gap — by design, not an error.

**Engineering Guide:** numbered articles (`NN Title Case.md`). Operational and procedural content only — no architecture.

**Stories:** per-story working folders (`Stories/[DEV-YYYYMMDD-XXXX] name/impl/`), archived by `/dev complete`. Not permanent reference docs.

---

## App README scope

A local dev quickstart only: what the app does, how to run it locally, links to HLD + LLD. If a README exceeds one page, something is in the wrong place — move it to `docs/`. This repository has one app and one README: the root `README.md` is the app README.
