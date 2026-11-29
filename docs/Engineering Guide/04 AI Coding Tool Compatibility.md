---
id: 48960fc2
type: Guide
title: AI Coding Tool Compatibility
description: Where the installed harness lives for Claude Code, the only selected provider, and which runtime procedures the skills and agents rely on.
tags: [claude-code, harness, skills, agents, providers, mcp]
generated: { by: artisyn-harness/4.2, at: 2026-11-28T17:01:26Z }
updated: { by: artisyn-harness/4.2, at: 2026-11-28T17:47:52Z }
---

# AI Coding Tool Compatibility

This repository's harness is installed for **Claude Code only**. The bootstrap package
maps its canonical skills and role definitions to Claude's native files. Those files are
editable project artifacts; `/implementation-harness patch harvest|apply` reconciles
later changes. There is no intermediate `.harness/skills` source and no continuous
generator.

| Artifact              | Path in this repository                    | Installed here                                             |
| --------------------- | ------------------------------------------ | ---------------------------------------------------------- |
| Instructions          | `CLAUDE.md`                                | Root instructions, Agents table                            |
| Skills                | `.claude/skills/<name>/SKILL.md`           | `dev` (companions in `patterns/`, `references/`, `templates/`, `interfaces/`, `scripts/`, `runtime/`); `implementation-harness` (the bootstrap package: launch, patch, reindex-graph) |
| Agents                | `.claude/agents/<name>.md`                 | `architect`, `docs-writer`, `onboarding`, `domain-dev`, `web-app` |
| Agent runtime         | `.claude/harness-runtime/`                 | `delegation.md`, `credentials.md`                          |
| Settings              | `.claude/settings.json`                    | Task and to-do tools enabled through `env`                 |
| MCP                   | `.mcp.json`                                | No servers declared                                        |

Shared documentation writes commands with Claude's `/` prefix and names `CLAUDE.md` as
the root instruction file. Skill companions are referenced by their path inside the
installed bundle (`patterns/…`, `runtime/…`), so the table above is the only place a
provider root path appears. Codex and Copilot are not installed; adding one takes a new
`/implementation-harness launch` that selects it, not a hand copy of these files.

Role instructions do not create enforced tool allowlists. An agent's `tools:` line limits
what Claude exposes to it. The guarded commands in `CLAUDE.md` hold because the agents
are told so, not because a permission rule blocks them. Local credentials stay in the
developer's environment or the untracked `.claude/settings.local.json`.

## Workflow contract and runtime procedures

The `dev` skill carries Claude runtime procedures in `.claude/skills/dev/runtime/` for
planning, task tracking, interaction, delegation, context recovery, browser checks,
credentials and review. Each procedure inspects what the session actually exposes;
installing the skill does not switch any native feature on.

- Tasks: the story's `2-report.md` owns durable progress; native task tools mirror it when available.
- Planning: the plan is written to `1-plan.md` and signed off there, with or without native Plan mode.
- Delegation: role scope and independent review are kept. If a worker cannot spawn a reviewer,
  the orchestrator dispatches it. Self-review is never labelled independent review.
- Context: a checkpoint is persisted and artifacts are re-read on resume.
- Browser: navigation, console, network and DOM checks are confirmed separately; a missing
  capability is recorded, never inferred from a screenshot.

Bootstrap installation state lives in `.harness/state/` (answers, registry and package
identity are tracked; runs, reports and baselines are ignored). Story reports under
`docs/Stories/` remain the workflow state.
