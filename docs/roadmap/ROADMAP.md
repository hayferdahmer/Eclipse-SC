# Eclipse SC roadmap

Version policy and planned release milestones: [VERSIONING_AND_RELEASE_ROADMAP.md](VERSIONING_AND_RELEASE_ROADMAP.md). Later milestones are candidates, not commitments; 1.0.0 is the only currently defined release scope.

> Status: 2026-12-21. PR #1–#4 and PR #6 are merged. PR #5 WPF Shell + Dashboard CI passed on head `15c99c21edffb264ba4881dc4ef74e5e8908345a` (run #35); clean Windows 11 x64 client verification remains pending. No Startup Manager or file-mutation feature is verified yet.

## Phase 0 — Product, architecture and research foundation

Status: In progress
- [x] Product vision and initial 1.0.0 scope.
- [x] Architecture, security model and repository structure.
- [x] ADR-0001, ADR-0002 and ADR-0003 accepted.
- [x] Git workflow, documentation and test strategy.
- [x] Design system and third-party asset policy.
- [x] Engineering reference library and research policy merged in PR #1.
- [x] Initial solution skeleton and Windows CI verified in PR #2; [verification report](../quality/verification/2026-12-20-initial-windows-ci.md).
- [x] 1.0.0 Cleaner decision: CAND-01 Deferred; all file-cleanup/deletion functionality excluded from 1.0.0.
- [ ] Cleaner catalog/threat-model/harness review for any post-1.0.0 proposal (documentation merged; review/approval gates remain open).
- [ ] CI required checks and main branch protection.
- [ ] Dependency baseline and code analyzers review.

## Phase 1 — 1.0.0 shell

- [ ] Initial WPF shell, MVVM dashboard state, refresh command and centralized dark design tokens (PR #5; CI PASS, Windows 11 client UI verification pending).
- [ ] Explicit Desktop composition root and global UI/task exception boundaries for the initial shell (PR #5; CI PASS, Windows 11 client verification pending); structured logging/DI framework selection remains pending.
- [ ] Settings storage and SQLite migrations, only after persistence requirements are approved.
- [x] CI build and baseline tests.

## Phase 2 — System overview

- [ ] Initial read-only OS identity and processor identity/count retrieval (PR #5; CI PASS, Windows 11 client verification pending).
- [ ] Initial sampled CPU utilization, physical memory and fixed local drive metrics via Windows adapter (PR #5; CI verification pending).
- [ ] Initial Dashboard with loading, success, provider-error and empty-drive states (PR #5; CI PASS, Windows 11 client verification pending).

## Phase 3 — Startup Manager

- [ ] Supported source inventory.
- [ ] Read-only enumeration.
- [ ] Safe enable/disable only for reviewed entry types, with backup.
- [ ] Restore and verification.
- [ ] System/security/unknown entry exclusions.

## Phase 4 — Release hardening

- [ ] Local settings, activity/history and diagnostic export.
- [ ] Accessibility, DPI and UI/E2E verification.
- [ ] Dependency/security review.
- [ ] Installer, uninstall and upgrade tests.
- [ ] Code signing and release pipeline.
- [ ] Clean Windows 11 x64 verification.
- [ ] Full 1.0.0 verification report, checksums and release tag.

## Later — Cleaner (not part of 1.0.0)

CAND-01 remains Deferred. Any future Cleaner work requires a separate product decision and approval of the category catalog, threat model, isolated harness and disposable Windows 11 evidence. Do not infer implementation authorization from PR #3's documentation CI.

## Later — RASKOL Ultimate

Gaming profiles, advanced sensor support and explainable performance recommendations are future work, not 1.0.0.

## Scope guard

Do not claim a feature is implemented because its project boundary or interface exists. Do not begin Cleaner harness code or Cleaner production code without explicit approval of the category catalog, threat model and harness. Do not add a Privileged Broker, SQLite dependency, logging framework, installer or other package merely because the architecture anticipates it; require a feature need and reviewed decision first.
