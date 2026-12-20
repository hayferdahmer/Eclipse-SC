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
- [ ] Define and approve exact cleanup categories and per-category ownership.
- [ ] Threat model and abuse-case analysis.
- [ ] Isolated Windows filesystem test harness and adversarial fixtures.
- [ ] Read-only scan engine.
- [ ] Preview/selection.
- [ ] Safe execution with repeated validation.
- [ ] Partial-failure reporting and history.
- [ ] Security/regression matrix.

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
