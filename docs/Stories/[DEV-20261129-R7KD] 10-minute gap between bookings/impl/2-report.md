---
type: Implementation Report
title: DEV-20261129-R7KD 10-minute gap between bookings - Report
description: Living implementation report for the story that requires a 10-minute gap between bookings of the same room.
tags: [story, booking-rules, gap, web-app]
generated: { by: process:dev-context, at: 2026-11-29T21:06:31Z }
updated: { by: process:dev-context, at: 2026-11-29T21:06:31Z }
---

# DEV-20261129-R7KD: 10-minute gap between bookings — Report

| Field  | Value                                                                                                          |
| ------ | -------------------------------------------------------------------------------------------------------------- |
| Story  | DEV-20261129-R7KD                                                                                              |
| Branch | `feature/booking-gap`                                                                                          |
| PR     | —                                                                                                              |
| Author | savinnp                                                                                                        |
| Status | 🔄 In Progress                                                                                                 |
| Phase  | 🎯 Context ✅ · 🚀 Ceremony ✅ · 📋 Plan ✅ · 🔨 Implement ✅ · 🧪 Test ✅ · 📝 Document 🔄 · 🏁 Completion ⏳ |

Task tracking: the Claude desktop app's task list (`update_plan`) mirrors the seven stages; this report is authoritative.

## Progress

| #   | Step | Status | Notes | Test | Docs |
| --- | ---- | ------ | ----- | ---- | ---- |
| 1   | Domain: gap contract (`MinimumGap`, `GapTooShort`, `WithMinimumGap`) | ✅ Done | `@domain-dev`; 2 files; build 0 warnings, 48/48 tests as on the baseline | ✅ |      |
| 2   | Tests: domain gap cases | ✅ Done | `@domain-dev`; 34 cases, 3 red as planned (gap not in `Validate` yet), 31 green; review fix RF-014/015 → 36 green; Test-stage fix RF-018..021 → 43 green | ✅ |      |
| 3   | Tests: API gap cases | ✅ Done | `@web-app`; 29 cases, 3 red as planned (201 instead of 409), 26 green; review fix RF-014/016 → 30 green; Test-stage fix RF-024/025 → 31 green | ✅ |      |
| 4   | Domain: the gap rule in `Validate` | ✅ Done | `@domain-dev`; domain 34/34; API gap cases still red (AC-6 rule-only evidence); overlap search restructured, same behaviour; AC-6 rerun on `e789e41` in Test | ✅ |      |
| 5   | Web: pre-filter and 409 in `BookingService` | ✅ Done | `@web-app`; build 0 warnings; 63/63 tests (34 + 29); AC-7/AC-9 inspected; `@architect` review: go; AC-10 on the page in Test | ✅ |      |

<!--
Status values : ⏳ Pending · 🔄 Active · ✅ Done · ⚠️ Blocked · ⏭️ Skipped
Test / Docs   : ✅ done · — not applicable · (empty) = not yet run
-->

## Stage Metrics

<!-- dev-metrics-stage:start -->
Source: [stat.json](stat.json). **Elapsed** = wall-clock time from the stage's first start to its completion (includes any wait). **Work** = summed observed work intervals (active effort) within that span. **Wait** = summed observed wait intervals (blocked on developer input, approval, or an external dependency) within that span. Work + Wait can read less than Elapsed when time went unclassified, or more after a retry reopened the stage. Durations are shown as `Xh Ym Zs`, rounded to the nearest second; open intervals are excluded from Elapsed/Work/Wait. **Flags** surfaces non-initial attempt triggers (🔁 retried/rework, 🔀 scope change, 🔓 reopened) and any failed check (⚠️), derived from recorded data — never a new judgment call — so a reader can scan for problem stages without parsing every row. Token subtotals have unavailable coverage; ticket usage is not allocated to individual units.

Observed work: 41m 42s · Wait: 20h 52m 44s · Unclassified: 2m 0s

| Stage | Started (UTC) | Completed (UTC) | Elapsed | Work | Wait | Input tokens | Output tokens | Coverage | Attempts | Failed checks | Flags |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| context | 2026-11-29T21:07:04.512Z | 2026-11-29T21:09:21.754Z | 2m 17s | 1m 14s | 1m 4s | unavailable | unavailable | from_tracking_start | 1 | 0 | — |
| ceremony | 2026-11-29T21:09:21.871Z | 2026-11-29T21:12:06.618Z | 2m 45s | 17s | 2m 28s | unavailable | unavailable | from_tracking_start | 1 | 0 | — |
| plan | 2026-11-29T21:12:06.994Z | 2026-11-30T17:56:48.997Z | 20h 44m 42s | 12m 28s | 20h 32m 14s | unavailable | unavailable | from_tracking_start | 1 | 0 | — |
| implement | 2026-11-30T17:56:49.182Z | 2026-11-30T18:32:53.446Z | 36m 4s | 19m 21s | 14m 50s | unavailable | unavailable | from_tracking_start | 1 | 1 | ⚠️ failed check |
| test | 2026-11-30T18:32:53.590Z | unavailable | unavailable | 8m 23s | 2m 8s | unavailable | unavailable | from_tracking_start | 1 | 0 | — |
| document | unavailable | unavailable | unavailable | 0s | 0s | unavailable | unavailable | from_tracking_start | 0 | 0 | — |
| completion | unavailable | unavailable | unavailable | 0s | 0s | unavailable | unavailable | from_tracking_start | 0 | 0 | — |

Quality (recorded inventory): findings 27 · open 1 · PR findings 10 · critical 0 · debt 2 · tests written 28 · latest failed cases 0 · failed test runs 1. Counts describe recorded coverage, not a quality score; kind/severity/resolution breakdowns are in [stat.json](stat.json).
<!-- dev-metrics-stage:end -->

## Step Metrics

<!-- dev-metrics-step:start -->
Source: [stat.json](stat.json). **Elapsed** = wall-clock time from the step's first start to its completion (includes any wait). **Work** = summed observed work intervals (active effort) within that span. **Wait** = summed observed wait intervals (blocked on developer input, approval, or an external dependency) within that span. Work + Wait can read less than Elapsed when time went unclassified, or more after a retry reopened the step. Durations are shown as `Xh Ym Zs`, rounded to the nearest second; open intervals are excluded from Elapsed/Work/Wait. **Flags** surfaces non-initial attempt triggers (🔁 retried/rework, 🔀 scope change, 🔓 reopened) and any failed check (⚠️), derived from recorded data — never a new judgment call — so a reader can scan for problem steps without parsing every row. Token subtotals have unavailable coverage; ticket usage is not allocated to individual units.

Observed work: 41m 42s · Wait: 20h 52m 44s · Unclassified: 2m 0s

| Step | Started (UTC) | Completed (UTC) | Elapsed | Work | Wait | Input tokens | Output tokens | Coverage | Attempts | Failed checks | Flags |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| step-01: Domain: gap contract | 2026-11-30T17:56:50.148Z | 2026-11-30T18:09:42.641Z | 12m 52s | 4m 15s | 8m 38s | unavailable | unavailable | from_tracking_start | 1 | 1 | ⚠️ failed check |
| step-02: Tests: domain gap cases | 2026-11-30T18:10:09.836Z | 2026-11-30T18:29:32.911Z | 19m 23s | 2m 51s | 0s | unavailable | unavailable | from_tracking_start | 2 | 0 | 🔁 rework |
| step-03: Tests: API gap cases | 2026-11-30T18:12:05.208Z | 2026-11-30T18:30:56.707Z | 18m 51s | 2m 54s | 0s | unavailable | unavailable | from_tracking_start | 2 | 0 | 🔁 rework |
| step-04: Domain: gap rule in Validate | 2026-11-30T18:13:50.224Z | 2026-11-30T18:15:53.344Z | 2m 3s | 2m 3s | 0s | unavailable | unavailable | from_tracking_start | 1 | 0 | — |
| step-05: Web: pre-filter and 409 in BookingService | 2026-11-30T18:16:17.286Z | 2026-11-30T18:23:33.488Z | 7m 16s | 7m 16s | 0s | unavailable | unavailable | from_tracking_start | 1 | 0 | — |
<!-- dev-metrics-step:end -->

## Review Findings

| ID  | Stage | Origin | Kind | Deviation type | Severity | Classification | Finding | Evidence | Resolution | TD  | Decision |
| --- | ----- | ------ | ---- | -------------- | -------- | -------------- | ------- | -------- | ---------- | --- | -------- |
| RF-001 | plan | plan-audit | deviation | contradiction | medium | introduced | The story changes two settled HLD v1 decisions: "back-to-back allowed" and "Four rooms give at most 160 bookings per day" | HLD v1 System Overview.md:77; HLD v1 Containers/Web App.md:69; System Sizing.md:57 | open | — | Authorised by the developer: the story request requires updating System Overview and the Web App container; intent answer 1 "Да на все три" (2026-11-29) adds the capacity figures. Resolves to doc-updated when the Document stage has updated the HLD |
| RF-002 | plan | plan-audit | docs | — | low | introduced | The plan's doc list missed four docs that describe the changed behaviour | LLD Web App/00 Overview.md:41, 94-102; Principles and Patterns.md:29-37, 65-66; HLD Containers/Database.md:39, 55; 01 Conventions.md:60, 62, 63 | fixed | — | Auto-applied to 1-plan.md Solution (docs list), no scope change; plan approved by the developer ("Plan OK, go") |
| RF-003 | plan | plan-audit | docs | — | low | introduced | The doc list only partly covered stale spots inside the docs it named (sequence, transaction row, sizing summary and formula, code and test counts) | System Overview.md:56, 63-64, 78; System Sizing.md:13-14, 57, 72-73; Booking Rules.md:48, 97; HTTP API.md:105 | fixed | — | Auto-applied to 1-plan.md Solution (docs list), no scope change; plan approved by the developer ("Plan OK, go") |
| RF-004 | plan | plan-audit | design | — | low | introduced | The `existingBookings` param doc does not say what the caller must include once the gap exists | BookingRules.cs:18-20 | fixed | — | Auto-applied: Step 4 now updates the `<param>` (every same-room booking intersecting `WithMinimumGap`); plan approved by the developer |
| RF-005 | plan | plan-audit | design | — | info | introduced | The planned `WithMinimumGap` summary described the Web caller's call order from inside the domain library | 1-plan.md Step 1 (first version) | fixed | — | Auto-applied: summary phrased as a property of the helper ("safe for any DateTime"); plan approved by the developer |
| RF-006 | plan | plan-audit | design | — | info | introduced | A naive clamp `start - MinimumGap < DateTime.MinValue` throws before it compares | 1-plan.md Step 1 | fixed | — | Auto-applied: Step 1 names the overflow-free checks; the clamp test in Step 2 guards it; plan approved by the developer |
| RF-007 | plan | plan-audit | design | — | info | introduced | The clamp also protects the schedule page (`/?date=0001-01-01`, start 00:00), not only the API | Home.razor:177-179 | fixed | — | Auto-applied: named in the Solution's clamp decision; covered by the domain clamp test (AC-8); plan approved by the developer |
| RF-008 | plan | plan-audit | improve | — | low | introduced | The tests step touched two .NET projects with two owners | 03-plan.md Step 2 rules; 1-plan.md Step 2 (first version) | fixed | — | Auto-applied: split into Step 2 (domain tests) and Step 3 (API tests), steps renumbered; plan approved by the developer |
| RF-009 | plan | plan-audit | improve | — | info | introduced | The domain gap message names the `Existing` helper's fixed topic "Existing meeting", not "Standup" | BookingRulesTests.cs:19-27 | fixed | — | Auto-applied to AC-5 and Step 2; plan approved by the developer |
| RF-010 | plan | plan-audit | improve | — | info | introduced | AC-6's "rule only" evidence was not repeatable by a later evaluator | 1-plan.md AC-6 (first version) | fixed | — | Auto-applied: AC-6 names the rerun on the Step 4 commit; Steps 4 and 5 are committed separately; plan approved by the developer |
| RF-011 | plan | plan-audit | improve | — | info | advisory | The concurrency test only sends identical slots; a parallel gap case (10:00–11:00 vs 11:05–12:00) is not tested | BookingApiTests.cs:199-208 | accepted | — | No new race: the gap check runs under the same `BEGIN IMMEDIATE` lock that the existing concurrency test proves; the auditor agrees ("no new race") |
| RF-012 | plan | plan-audit | improve | — | info | introduced | `from` is a contextual LINQ keyword, and the transaction comment mentions only overlaps | BookingService.cs:39-40, 49-51 | fixed | — | Auto-applied: Step 5 uses `windowStart`/`windowEnd` and updates the comment; plan approved by the developer |
| RF-013 | plan | plan-audit | improve | — | info | advisory | No test checks the gap message under a culture whose time separator is not ":" | BookingRulesTests.cs (no culture cases) | accepted | — | Consistent with the existing messages, which have no culture test either; the message uses `CultureInfo.InvariantCulture` as the conventions require, checked in the Test stage review |
| RF-014 | implement | implementation-review | improve | — | low | introduced | The zero gap before a booking (09:00–10:00 against 10:00–11:00) lost its test: the removed back-to-back theory covered it as allowed, and no new case rejects it | BookingRulesTests.cs:111-114; BookingApiTests.cs:110-113 | fixed | — | Developer chose to fix ("Yes, fix and defer"): 09:00–10:00 added to both theories by `@domain-dev` and `@web-app`; `dotnet test` 36 + 30 = 66 passed (check `step-03-test-run-02`) |
| RF-015 | implement | implementation-review | improve | — | info | introduced | "Overlap first" is tested only when the overlapping booking starts before the gap booking | BookingRulesTests.cs:134-143 | fixed | — | Developer chose to fix: `Overlap_is_reported_instead_of_the_gap_when_the_too_close_booking_is_earlier` added by `@domain-dev` (09:00–09:55 and 10:30–11:00, request 10:00–10:45 → one `Overlap`); domain 36/36 (check `step-02-test-domain-run-02`) |
| RF-016 | implement | implementation-review | improve | — | info | introduced | The API gap test does not assert the title "Booking conflict" that AC-1 names | BookingApiTests.cs:114-125 | fixed | — | Developer chose to fix: `Assert.Equal("Booking conflict", problem.Title)` added by `@web-app`; API 30/30 (check `step-03-test-run-02`) |
| RF-017 | implement | implementation-review | bug | — | low | pre-existing | Listing the last day of the date range throws: `GET /api/bookings?date=9999-12-31` returns 500 and `/?date=9999-12-31` breaks the page's circuit (`dayStart.AddDays(1)`); "next day" on that date also throws | BookingService.cs:26; Home.razor:15, 150, 153 | tech-debt | TD-1 | Not caused by this story; AC-9 keeps `GetBookingsAsync` unchanged. Deferral authorised by the developer ("Yes, fix and defer", 2026-11-30) |
| RF-018 | test | pr-review | improve | — | low | introduced | The rejection side of the gap boundary is tested only at 0 and 5 minutes: a window built from 9 minutes instead of `MinimumGap` would pass every test | BookingRulesTests.cs:111-115 | fixed | — | Developer: "Fix all, defer TD-2". `@domain-dev` added 11:09–12:00 and 09:00–09:51; domain 43/43 (check `test-fix-domain-run-01`) |
| RF-019 | test | pr-review | improve | — | low | introduced | No test proves conflicts are skipped for an interval that is invalid on its own; removing the `timeErrors.Count == 0` guard breaks nothing (gap: introduced; overlap: pre-existing) | BookingRules.cs:39; BookingRulesTests.cs:212-227 | fixed | — | Developer: "Fix all, defer TD-2". `@domain-dev` added `Conflicts_are_not_checked_for_an_invalid_interval` (3 cases); domain 43/43 |
| RF-020 | test | pr-review | improve | — | info | introduced | Which neighbour is reported when both are too close (the earlier one) is not pinned, and no test passes bookings out of order | BookingRules.cs:43, 57 | fixed | — | Developer: "Fix all, defer TD-2". `@domain-dev` added `Earlier_booking_is_reported_when_both_neighbours_are_too_close` (bookings passed out of order); domain 43/43 |
| RF-021 | test | pr-review | improve | — | info | introduced | No test shows a conflict error reported together with a text error (gap: introduced; overlap: pre-existing) | BookingRulesTests.cs:212-227 | fixed | — | Developer: "Fix all, defer TD-2". `@domain-dev` added `Gap_conflict_is_reported_together_with_text_errors`; domain 43/43 |
| RF-022 | test | pr-review | docs | — | info | introduced | `MinimumGap` has no summary, and the name alone does not say "between bookings of the same room" | BookingRules.cs:12 | fixed | — | Developer: "Fix all, defer TD-2". `@domain-dev` added the one-line summary (comment only); build 0 warnings (check `test-fix-build-run-01`) |
| RF-023 | test | pr-review | docs | — | info | introduced | The `existingBookings` param doc reads as if only other rooms' bookings may be extra; same-room bookings farther than the gap are ignored too | BookingRules.cs:22-23 | fixed | — | Developer: "Fix all, defer TD-2". `@domain-dev` reworded the param doc as proposed (comment only); build 0 warnings |
| RF-024 | test | pr-review | improve | — | low | introduced | The 409 gap API test checks `Title` and `Detail` but not the `errors` list, which the conventions require and the 400 tests check | BookingApiTests.cs:119-126 | fixed | — | Developer: "Fix all, defer TD-2". `@web-app` added the `Errors` assertion; API 31/31 (check `test-fix-all-run-01`) |
| RF-025 | test | pr-review | improve | — | low | introduced | No API test covers a conflict together with a broken rule (409 wins, all messages listed); pre-existing for `Overlap`, extended to `GapTooShort` | BookingService.cs:10; HTTP API.md:92 | fixed | — | Developer: "Fix all, defer TD-2". `@web-app` added `Booking_with_a_gap_conflict_and_a_broken_rule_returns_409_with_all_messages`; API 31/31 |
| RF-026 | test | pr-review | improve | — | info | pre-existing | After a failed create the page does not reload bookings, so a conflict message can name a booking someone else added that the grid does not show yet | Home.razor:181-185 | tech-debt | TD-2 | Outside this story (UI unchanged by intent). Deferral authorised by the developer ("Fix all, defer TD-2", 2026-11-30) |
| RF-027 | test | pr-review | performance | — | info | pre-existing | The pre-filter has no lower bound on `Start`, so each create reads the room's whole booking history under the write lock | BookingService.cs:53-55; System Sizing.md:57-58 | accepted | — | Ruled out at the planned scale: ≤ 40 bookings a day, about 3,650 rows per room per year (System Sizing); the plan kept the query shape on purpose; the architect review reached the same conclusion |

<!-- One row per underlying issue; see patterns/review-gate.md. Empty means no recorded findings, not proof of review. -->

## Implementation Notes

- Context: the reading before the developer allowed the story files was not recorded in metrics; the developer asks before every write, so `init` ran after that approval.

### Step 1 — Domain: gap contract

As planned (`@domain-dev`): `MinimumGap`, `WithMinimumGap` (overflow-free clamp) and
`GapTooShort` added; `Validate` untouched. Environment incident before verification: the first
baseline `dotnet test` (check `step-01-test-baseline-01`) failed with MSB3027/MSB3021 because the
developer's running `RoomBooking.Web.exe` (PID 15380, started 2026-11-29 20:05 local) locked
`src/RoomBooking.Web/bin/Debug/net10.0/RoomBooking.Domain.dll`; domain tests had passed 27/27. Not
a code failure. The developer stopped the app. Because the working tree already held Step 1, the
baseline was rerun on `HEAD` (`c9b0dc0`) exported with `git archive` to the scratchpad
(`step-01-test-baseline-02`): 27 + 21 = 48 passed. Step 1 verification in the working tree:
`dotnet build` 0 warnings, 0 errors; `dotnet test` 48/48. Worker notes: `UnknownRoom` shifts from
9 to 10 (nothing stores the number); the `GapTooShort` summary can say "without overlapping it"
once Step 4 is in.

### Step 2 — Tests: domain gap cases

As planned (`@domain-dev`): `Back_to_back_bookings_are_allowed` (2 cases) replaced by 6 tests with
9 cases; 27 → 34. `dotnet test tests/RoomBooking.Domain.Tests`: exactly the 3 "is_rejected" cases
red (`Assert.Single() Failure: The collection was empty`), 31 green. Recorded as an acceptance
check, not a failed test run. The clamp test spells out 10 minutes instead of reading
`MinimumGap`, so a change to the constant fails a test.

### Step 3 — Tests: API gap cases

As planned (`@web-app`): 4 tests with 8 cases; 21 → 29. `dotnet test tests/RoomBooking.Web.Tests`:
exactly the 3 "returns_409" cases red (Expected `Conflict`, Actual `Created`), 26 green, including
both edge-of-range cases (400). Recorded as an acceptance check. The edge cases guard today's
behaviour; they would catch a later removal of the clamp in `WithMinimumGap`.

### Step 4 — Domain: the gap rule in `Validate`

As planned (`@domain-dev`), with one small divergence: the plan said the overlap branch stays as
it is, and the worker restructured its lookup. `existingBookings` is now filtered to the room and
sorted by `Start` once (`sameRoom`), then searched for the overlap and, only if none, for a booking
inside `WithMinimumGap(request.Start, request.End)`. Behaviour is unchanged: the same `Overlaps`
test, the same earliest-by-`Start` pick and the same message; the existing overlap tests pass.
Accepted as a small, readability-only change. The `existingBookings` param doc now states the
caller's contract; the `GapTooShort` summary says "without overlapping it". When bookings sit
within the gap on both sides, the earlier one is reported (as planned; no test pins it).
Verification: domain 34/34 green; API 29 cases with exactly the 3 "returns_409" cases still red
(`Created`), which is AC-6's rule-only evidence (check `step-04-acceptance-ac6-01`). The
`@architect` review the worker asked for is scheduled once, after Step 5, and covers Steps 1-5.

### Step 5 — Web: pre-filter and 409 in `BookingService`

As planned (`@web-app`): `IsConflict` covers `Overlap` and `GapTooShort`; the pre-filter takes
`(windowStart, windowEnd)` from `BookingRules.WithMinimumGap` outside the lambda and keeps the same
query shape; `possiblyOverlapping` renamed `nearbyBookings`; the transaction comment mentions the
gap. Verification: `dotnet build` 0 warnings, 0 errors; `dotnet test` 34 + 29 = 63 passed,
including the concurrency test and the 3 gap cases that were red. `git diff main`: the query stays
between `BeginTransactionAsync` and `SaveChangesAsync`/`CommitAsync` (AC-7); nothing under
`Data/`, no `appsettings*.json`, no `Program.cs` (AC-9). `@architect` satellite review of Steps
1-5: go. Coverage it confirmed: the overlap path is unchanged after the Step 4 restructure; the
pre-filter still sends two SQL parameters inside the transaction and uses the `(RoomId, Start)`
index; both codes map to 409 and nothing reads the enum as a number; the schedule page shows the
message without changes; the domain library still has no web/EF references; invariant formatting
and comments follow the conventions. For the Document stage: LLD line references into
`BookingRules.cs`, `BookingError.cs`, `BookingService.cs` and `BookingApiTests.cs` have shifted
(Schema.md, Booking Service.md, Booking Rules.md, Principles and Patterns.md).

### Review fix (after the Implement review)

The developer chose "Yes, fix and defer". Steps 2 and 3 were reopened (`review_feedback`):
`@domain-dev` added the 09:00–10:00 rejection case and an overlap-first case where the too-close
booking is earlier (RF-014, RF-015); `@web-app` added 09:00–10:00 and the "Booking conflict" title
assertion (RF-014, RF-016). `dotnet build` 0 warnings; `dotnet test` 36 + 30 = 66 passed. RF-017
(pre-existing 500 on 9999-12-31) is deferred as TD-1. Commits are grouped by project because
Steps 1 and 4 edit the same files; the API-tests commit sits before the service commit, so the
rule-only state of AC-6 can be checked out and rerun (its 4 API gap cases are red there by design).

### Test stage review (component owners)

`@domain-dev` and `@web-app` reviewed their components read-only: no critical, high or medium
findings; RF-018 to RF-027 recorded. Coverage they confirmed: every intent example, half-open
boundaries, the clamp, invariant formatting, no web/EF references in the domain; transaction
scope, SQL parameters, 409 mapping and ProblemDetails shape, office-local times, no new
configuration, per-test SQLite files. For the Document stage (LLD lag, not a finding): HTTP API.md
sequence branch "errors contain Overlap" and ":92 any error is an overlap → 409", and Booking
Service.md "No overlap under concurrency" also need the gap.

### Test stage: checks, fixes and acceptance criteria

Build 0 warnings; `dotnet test` 66/66 on the Implement commits (`test-suite-run-01`). AC-6 rerun on
`e789e41` exported with `git archive` (rule and API tests, service unchanged): 4 gap cases red with
`Created`; green at `HEAD` (`test-ac6-rerun-01`). AC-10 on the schedule page in the built-in browser
against the developer-started app (`test-ac10-browser-01`, source self): exact gap message, nothing
added, grid unchanged; the test booking on 2026-12-15 was deleted afterwards. The developer chose
"Fix all, defer TD-2": RF-018..RF-025 fixed by `@domain-dev` and `@web-app` (tests and two doc
comments, no behaviour change); RF-026 → TD-2; RF-027 accepted. The developer's app was still
running (PID 27040, port 5080) after they stopped it, so the final run used
`dotnet test --artifacts-path <scratchpad>`: same sources, separate output folder; 43 + 31 = 74
passed, build 0 warnings. Typecheck is the compiler (Build); no linter is configured.

## Tech Debt

| #   | Description | Type | Tracker | Finding | Owner | Next action |
| --- | ----------- | ---- | ------- | ------- | ----- | ----------- |
| TD-1 | Day listing and day navigation throw on the last day of the `DateTime` range (9999-12-31): API 500, broken page circuit. Pre-existing, out of this story's scope | cleanup | — | RF-017 | savinnp (developer) | Open a separate `fix/` story: bound `GetBookingsAsync`'s next-day computation and the page's "next day" link at the range end, with an API test for `?date=9999-12-31` |
| TD-2 | After a failed create the schedule page keeps its old grid, so an overlap or gap message can name a booking another person added after the page loaded. Pre-existing, outside this story (UI unchanged by intent) | ux | — | RF-026 | savinnp (developer) | Separate story: in `Home.razor`'s create error branch, reload the day's bookings when `result.IsConflict` |

<!--
Type values: blocker · dependency · cleanup · security · performance · ux
Tracker: always — (this project has no issue tracker; the column stays for the metrics scripts)
Rows are added here by the Implement stage (references/04-implement.md, tech debt while working on a step) as debt is discovered.
-->

## Test Results

| Project | Build | Tests | Typecheck | Lint | Written | Passed | Failed | Skipped | Evidence |
| ------- | ----- | ----- | --------- | ---- | ------- | ------ | ------ | ------- | -------- |
| tests/RoomBooking.Domain.Tests | ✅ 0 warnings | ✅ | — | — | 18 | 43 | 0 | 0 | Checks `test-fix-build-run-01`, `test-fix-all-run-01` (`dotnet test --artifacts-path` while the app held the default `bin/`); 27 cases on `main`, 2 removed, 18 new: `git diff main -- tests/RoomBooking.Domain.Tests` |
| tests/RoomBooking.Web.Tests | ✅ 0 warnings | ✅ | — | — | 10 | 31 | 0 | 0 | Checks `test-fix-build-run-01`, `test-fix-all-run-01`; 21 cases on `main`, 10 new: `git diff main -- tests/RoomBooking.Web.Tests` |

<!-- One row per non-overlapping project/suite scope, updated to its latest run.
Written = new test cases in this change, not files/assertions. Passed/Failed/Skipped
= latest runner case counts. Use unavailable when unknown, never infer counts from
exit status. Explicit 0 requires evidence; — is not measured. Evidence links runner
output and the diff supporting Written. Historical failed runs remain in stat.checks.
-->

## Documentation

| Doc / section | Tier | Action | Why | Done |
| ------------- | ---- | ------ | --- | ---- |

<!-- Written by the Document stage (references/06-document.md Step 3) before any doc
is touched; Done is ticked as @docs-writer returns each row. Tier is one from
Documentation/02 Structure.md. Action: new · updated · retired. Why points at the
plan Solution, an implementation note or an RF row. Empty means no doc impact was
identified, not that docs were skipped; say so in a line below the table. -->

## Efforts Spent

| Date | Phase | Human time | AI tokens | Notes |
| ---- | ----- | ---------- | --------- | ----- |
