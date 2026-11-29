---
id: 9f7cbce1
type: Reference
title: Documentation Index
description: Entry point to the Room Booking docs — target architecture, implemented components, engineering guide and story folders.
tags: [docs, index, navigation, hld, lld, engineering-guide]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:14:00Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:14:00Z }
---

# Room Booking documentation

Start with the tier that answers your question; each area keeps its own navigation.

| Question | Go to |
| -------- | ----- |
| What is the system and how is it meant to work? | [Target Architecture (HLD)](Target%20Architecture%20%28HLD%29/README.md) — active version, system overview, sizing, containers |
| How does the code work today? | [System Architecture (LLD)](System%20Architecture%20%28LLD%29/README.md) — one row per component doc |
| How do we write code, docs and commits? | [Engineering Guide](Engineering%20Guide/index.md) — conventions, documentation rules, terminology |
| How does a change go from request to merged code? | [Lifecycles](Engineering%20Guide/Lifecycles/index.md) — the `/dev` lifecycle and how docs flow |
| Where does a document belong? | [Documentation Structure](Engineering%20Guide/Documentation/02%20Structure.md) |

Story working folders live in `Stories/` once the first `/dev` story starts; they are
transient and archived to `Stories/archive/` when done.

The operational graph of these docs is in `.og/` (`node docs/.og/cli.mjs` from the
repository root).
