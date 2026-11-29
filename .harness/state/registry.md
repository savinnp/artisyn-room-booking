# Harness registry

Deployment allowlist for this project (Patch State, "Local bookkeeping"). One row per
permanent output installed by launch `20261128T163046Z-launch`. Canonical sources are
relative to the package's `canonical/` root; outputs are project-relative. Provider
`shared` means one physical file read by every selected provider (here only `claude`).

| Kind | Canonical source | Permanent output | Provider | Treatment | Status |
| ---- | ---------------- | ---------------- | -------- | --------- | ------ |
| companion | `skills/dev/interfaces/intent.md` | `.claude/skills/dev/interfaces/intent.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/announce-progress.md` | `.claude/skills/dev/patterns/announce-progress.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/approval-intelligent.md` | `.claude/skills/dev/patterns/approval-intelligent.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/approval-sign-off.md` | `.claude/skills/dev/patterns/approval-sign-off.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/do-report-commit.md` | `.claude/skills/dev/patterns/do-report-commit.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/metrics.md` | `.claude/skills/dev/patterns/metrics.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/phase-sign-off.md` | `.claude/skills/dev/patterns/phase-sign-off.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/review-gate.md` | `.claude/skills/dev/patterns/review-gate.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/satellite-review.md` | `.claude/skills/dev/patterns/satellite-review.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/session-continuity.md` | `.claude/skills/dev/patterns/session-continuity.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/task-tracking.md` | `.claude/skills/dev/patterns/task-tracking.md` | claude | copy/specialize | installed |
| companion | `skills/dev/patterns/write-confirm.md` | `.claude/skills/dev/patterns/write-confirm.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/00-router.md` | `.claude/skills/dev/references/00-router.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/01-context-gathering.md` | `.claude/skills/dev/references/01-context-gathering.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/02-ceremony.md` | `.claude/skills/dev/references/02-ceremony.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/03-plan.md` | `.claude/skills/dev/references/03-plan.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/04-implement.md` | `.claude/skills/dev/references/04-implement.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/05-test.md` | `.claude/skills/dev/references/05-test.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/06-document.md` | `.claude/skills/dev/references/06-document.md` | claude | copy/specialize | installed |
| companion | `skills/dev/references/07-completion.md` | `.claude/skills/dev/references/07-completion.md` | claude | copy/specialize | installed |
| companion | `skills/dev/scripts/constants.mjs` | `.claude/skills/dev/scripts/constants.mjs` | claude | copy/specialize | installed |
| companion | `skills/dev/scripts/quality.mjs` | `.claude/skills/dev/scripts/quality.mjs` | claude | copy/specialize | installed |
| companion | `skills/dev/scripts/quality.test.mjs` | `.claude/skills/dev/scripts/quality.test.mjs` | claude | copy/specialize | installed |
| companion | `skills/dev/scripts/timing.mjs` | `.claude/skills/dev/scripts/timing.mjs` | claude | copy/specialize | installed |
| companion | `skills/dev/scripts/timing.test.mjs` | `.claude/skills/dev/scripts/timing.test.mjs` | claude | copy/specialize | installed |
| companion | `skills/dev/scripts/utils.mjs` | `.claude/skills/dev/scripts/utils.mjs` | claude | copy/specialize | installed |
| skill | `skills/dev/TEMPLATE.md` | `.claude/skills/dev/SKILL.md` | claude | specialize | installed |
| companion | `skills/dev/templates/plan.md` | `.claude/skills/dev/templates/plan.md` | claude | copy/specialize | installed |
| companion | `skills/dev/templates/report.md` | `.claude/skills/dev/templates/report.md` | claude | copy/specialize | installed |
| companion | `skills/dev/templates/stat.json` | `.claude/skills/dev/templates/stat.json` | claude | copy/specialize | installed |
| companion | `skills/dev/templates/stat.schema.json` | `.claude/skills/dev/templates/stat.schema.json` | claude | copy/specialize | installed |
| runtime | `adaptors/claude/planning.md` | `.claude/skills/dev/runtime/planning.md` | claude | copy | installed |
| runtime | `adaptors/claude/task-tracking.md` | `.claude/skills/dev/runtime/task-tracking.md` | claude | copy | installed |
| runtime | `adaptors/claude/delegation.md` | `.claude/skills/dev/runtime/delegation.md` | claude | copy | installed |
| runtime | `adaptors/claude/interaction.md` | `.claude/skills/dev/runtime/interaction.md` | claude | copy | installed |
| runtime | `adaptors/claude/context.md` | `.claude/skills/dev/runtime/context.md` | claude | copy | installed |
| runtime | `adaptors/claude/browser.md` | `.claude/skills/dev/runtime/browser.md` | claude | copy | installed |
| runtime | `adaptors/claude/credentials.md` | `.claude/skills/dev/runtime/credentials.md` | claude | copy | installed |
| runtime | `adaptors/claude/review.md` | `.claude/skills/dev/runtime/review.md` | claude | copy | installed |
| agent | `agents/architect/TEMPLATE.md` | `.claude/agents/architect.md` | claude | specialize | installed |
| agent | `agents/docs-writer/TEMPLATE.md` | `.claude/agents/docs-writer.md` | claude | specialize | installed |
| agent | `agents/onboarding/TEMPLATE.md` | `.claude/agents/onboarding.md` | claude | specialize | installed |
| agent | `agents/layer/TEMPLATE.md` | `.claude/agents/domain-dev.md` | claude | specialize | installed |
| agent | `agents/layer/TEMPLATE.md` | `.claude/agents/web-app.md` | claude | specialize | installed |
| agent-runtime | `adaptors/claude/delegation.md` | `.claude/harness-runtime/delegation.md` | claude | copy | installed |
| agent-runtime | `adaptors/claude/credentials.md` | `.claude/harness-runtime/credentials.md` | claude | copy | installed |
| config | `mcp.json` | `.mcp.json` | claude | reconcile | installed |
| guide | `docs/Engineering Guide/01 Conventions.md` | `docs/Engineering Guide/01 Conventions.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/03 Engineer Role.md` | `docs/Engineering Guide/03 Engineer Role.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/04 AI Coding Tool Compatibility.md` | `docs/Engineering Guide/04 AI Coding Tool Compatibility.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Documentation/01 Principles.md` | `docs/Engineering Guide/Documentation/01 Principles.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Documentation/02 Structure.md` | `docs/Engineering Guide/Documentation/02 Structure.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Documentation/03 HLD Intent.md` | `docs/Engineering Guide/Documentation/03 HLD Intent.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Documentation/04 LLD Intent.md` | `docs/Engineering Guide/Documentation/04 LLD Intent.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Documentation/07 Terminology.md` | `docs/Engineering Guide/Documentation/07 Terminology.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Lifecycles/00 Overview.md` | `docs/Engineering Guide/Lifecycles/00 Overview.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Lifecycles/01 Dev Lifecycle.md` | `docs/Engineering Guide/Lifecycles/01 Dev Lifecycle.md` | shared | copy/specialize | installed |
| guide | `docs/Engineering Guide/Lifecycles/05 Documents Flow.md` | `docs/Engineering Guide/Lifecycles/05 Documents Flow.md` | shared | copy/specialize | installed |
| structure | `root-instructions/INTERFACE.md` | `CLAUDE.md` | claude | derive (interface: canonical/root-instructions/INTERFACE.md) | installed |
| config | `settings.json` | `.claude/settings.json` | claude | reconcile | installed |
| index | — | `docs/System Architecture (LLD)/index.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/README.md` | shared | derive | installed |
| index | — | `docs/System Architecture (LLD)/Web App/index.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/00 Overview.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/Booking Rules.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/Booking Service.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/HTTP API.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/Day Schedule UI.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/Hosting and Configuration.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Web App/Principles and Patterns.md` | shared | derive | installed |
| index | — | `docs/System Architecture (LLD)/Database/index.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Database/00 Overview.md` | shared | derive | installed |
| architecture | — | `docs/System Architecture (LLD)/Database/Schema.md` | shared | derive | installed |
| index | — | `docs/Target Architecture (HLD)/index.md` | shared | derive | installed |
| architecture | — | `docs/Target Architecture (HLD)/README.md` | shared | derive | installed |
| index | — | `docs/Target Architecture (HLD)/v1/index.md` | shared | derive | installed |
| architecture | — | `docs/Target Architecture (HLD)/v1/System Overview.md` | shared | derive | installed |
| architecture | — | `docs/Target Architecture (HLD)/v1/System Sizing.md` | shared | derive | installed |
| index | — | `docs/Target Architecture (HLD)/v1/Containers/index.md` | shared | derive | installed |
| architecture | — | `docs/Target Architecture (HLD)/v1/Containers/Web App.md` | shared | derive | installed |
| architecture | — | `docs/Target Architecture (HLD)/v1/Containers/Database.md` | shared | derive | installed |
| index | — | `docs/Engineering Guide/index.md` | shared | derive | installed |
| index | — | `docs/Engineering Guide/Documentation/index.md` | shared | derive | installed |
| index | — | `docs/Engineering Guide/Lifecycles/index.md` | shared | derive | installed |
| index | — | `docs/README.md` | shared | derive | installed |
| index | — | `README.md` | shared | derive | installed |
| og | `docs/.og/og.config.json` | `docs/.og/og.config.json` | shared | copy (tool) / generated | installed |
| og | `docs/.og/cli.mjs` | `docs/.og/cli.mjs` | shared | copy (tool) / generated | installed |
| og | `docs/.og/constants.mjs` | `docs/.og/constants.mjs` | shared | copy (tool) / generated | installed |
| og | `docs/.og/schema.mjs` | `docs/.og/schema.mjs` | shared | copy (tool) / generated | installed |
| og | `docs/.og/utils.mjs` | `docs/.og/utils.mjs` | shared | copy (tool) / generated | installed |
| og | `docs/.og/docs.mjs` | `docs/.og/docs.mjs` | shared | copy (tool) / generated | installed |
| og | `docs/.og/edges.mjs` | `docs/.og/edges.mjs` | shared | copy (tool) / generated | installed |
| og | `docs/.og/docs-operational-graph.sqlite` | `docs/.og/docs-operational-graph.sqlite` | shared | copy (tool) / generated | installed |
| og | `docs/.og/gitignore` | `docs/.og/.gitignore` | shared | copy (tool) / generated | installed |
| og | `docs/.og/graph.mmd` | `docs/.og/graph.mmd` | shared | copy (tool) / generated | installed |
