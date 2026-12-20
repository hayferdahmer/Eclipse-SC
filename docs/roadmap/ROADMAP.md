# Eclipse SC roadmap

> Status: 2026-12-20. Engineering reference library merged. Initial solution skeleton and Windows CI baseline verified. No maintenance features have been implemented.

## Phase 0 — Product, architecture and research foundation

Status: In progress
- [x] Product vision and 1.0.0 scope.
- [x] Architecture, security model and repository structure.
- [x] ADR-0001, ADR-0002 and ADR-0003 accepted.
- [x] Git workflow, documentation and test strategy.
- [x] Design system and third-party asset policy.
- [x] Engineering reference library and research policy merged in PR #1.
- [x] Initial solution skeleton and Windows CI verified in PR #2; [verification report](../quality/verification/2026-12-20-initial-windows-ci.md).
- [ ] CI required checks and main branch protection.
- [ ] Dependency baseline and code analyzers review.

## Phase 1 — 1.0.0 shell

- [ ] WPF shell, MVVM, navigation and approved design system.
- [ ] Dependency injection, logging and exception boundaries.
- [ ] Settings storage and SQLite migrations.
- [x] CI build and unit test baseline.

## Phase 2 — System overview

- [ ] OS/system information.
- [ ] CPU/RAM/disk metrics.
- [ ] Dashboard and unsupported-data states.

## Phase 3 — Safe Cleaner — blocked pending safety design

- [x] Draft cleanup category catalog with candidate set and explicit 1.0.0 exclusions; [catalog](../product/CLEANUP_CATEGORY_CATALOG.md).
- [x] Draft Cleaner threat model; [threat model](../security/CLEANER_THREAT_MODEL.md).
- [x] Draft isolated Windows harness specification; [harness specification](../quality/CLEANER_WINDOWS_HARNESS_SPEC.md).
- [x] First technical design review completed; [review findings and blockers](../quality/CLEANER_DESIGN_REVIEW.md).
- [ ] Resolve design-review blockers: temp-root trust policy, semantic file-use limits, same-handle mutation and fixture teardown safety.
- [ ] Review and approve exact cleanup categories and per-category ownership.
- [ ] Review and approve threat model and residual risks.
- [ ] Implement the isolated test harness only after the design is approved.
- [ ] Run harness on a disposable Windows 11 environment and publish verification evidence.
- [ ] Separate user approval and implementation proposal.
- [ ] Read-only scan engine.
- [ ] Preview/selection.
- [ ] Safe execution with repeated validation.
- [ ] Partial-failure reporting and history.
- [ ] Security/regression matrix.

**Current gate:** the three design artifacts remain drafts. CAND-01 is Deferred pending proof of a safe root and defensible ownership/liveness policy. The first review identified unresolved TOCTOU and harness-teardown requirements. No test project, fixture code, Cleaner production code or destructive filesystem operation has been added. Do not begin harness code or Cleaner implementation until the category catalog, threat model and harness are reviewed and explicitly approved.

## Phase 4 — Startup Manager

- [ ] Supported source inventory.
- [ ] Safe enable/disable with backup.
- [ ] Restore and verification.
- [ ] System/security entry exclusions.

## Phase 5 — Release hardening

- [ ] Settings, diagnostic export and accessibility.
- [ ] Installer, uninstall and upgrade tests.
- [ ] Code signing and release pipeline.
- [ ] Full 1.0.0 verification report and release tag.

## Later — RASKOL Ultimate

Gaming profiles, advanced sensor support and explainable performance recommendations are future work, not 1.0.0.

## Scope guard

No Cleaner implementation until cleanup categories, threat model and isolated Windows test harness are reviewed and approved. Do not add a Privileged Broker, SQLite dependency, logging framework, installer or other package merely because the architecture anticipates it; require a feature need and reviewed decision first.
