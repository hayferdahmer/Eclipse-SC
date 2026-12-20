# Eclipse SC roadmap

> Status: 2026-12-20. Engineering reference library merged. Initial solution skeleton and Windows CI baseline verified. No maintenance features have been implemented. See the [1.0.0 release-readiness audit](../quality/RELEASE_READINESS_AUDIT_1.0.0.md) on the release-readiness branch.

## Phase 0 — Product, architecture and research foundation

Status: In progress
- [x] Product vision and initial 1.0.0 scope.
- [x] Architecture, security model and repository structure.
- [x] ADR-0001, ADR-0002 and ADR-0003 accepted.
- [x] Git workflow, documentation and test strategy.
- [x] Design system and third-party asset policy.
- [x] Engineering reference library and research policy merged in PR #1.
- [x] Initial solution skeleton and Windows CI verified in PR #2; [verification report](../quality/verification/2026-12-20-initial-windows-ci.md).
- [x] 1.0.0 Cleaner decision: CAND-01 Deferred; all file cleanup/deletion functionality excluded from 1.0.0.
- [ ] Cleaner catalog/threat-model/harness review for any post-1.0.0 proposal (PR #3 remains Draft).
- [ ] CI required checks and main branch protection.
- [ ] Dependency baseline and code analyzers review.

## Phase 1 — 1.0.0 shell

- [ ] WPF shell, MVVM, navigation and approved design system.
- [ ] Dependency injection, logging and exception boundaries.
- [ ] Settings storage and SQLite migrations, only after persistence requirements are approved.
- [x] CI build and baseline tests.

## Phase 2 — System overview

- [ ] OS/system information.
- [ ] CPU/RAM/disk metrics.
- [ ] Dashboard and unsupported-data states.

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
