# Eclipse SC roadmap

> Status: 2026-12-20. В репозитории пока только документационный фундамент; функциональность приложения не реализована.

## Phase 0 — Product, architecture and research foundation
Status: In progress — architecture foundation accepted; engineering reference library is under review
- [x] Название и репозиторий подтверждены.
- [x] main проверен; baseline зафиксирован.
- [x] Product vision и scope 1.0.0.
- [x] Архитектура, безопасность и repo structure.
- [x] ADR-0001, ADR-0002 и ADR-0003 приняты.
- [x] Git workflow, документационная и тестовая политика.
- [x] Дизайн-система и политика лицензирования сторонних ассетов.
- [x] Первичная инженерная библиотека: Microsoft Learn, .NET/WPF, Windows file-system APIs, Startup, diagnostics, testing, Windows Internals, runtime issues и community discussions.
- [x] Политика оценки источников и research-to-implementation workflow.
- [ ] Review/merge engineering reference library PR.
- [ ] CI и branch protection.
- [ ] Solution/project skeleton.
- [ ] Coding/analyzer/package baseline.

## Phase 1 — 1.0.0 shell
- [ ] WPF shell, MVVM, navigation, theme.
- [ ] DI, logging, error boundaries.
- [ ] Settings storage, SQLite migrations.
- [ ] CI build and unit test baseline.

## Phase 2 — System overview
- [ ] OS/system information.
- [ ] CPU/RAM/disk metrics.
- [ ] Dashboard and unsupported-data states.

## Phase 3 — Safe Cleaner
- [ ] Feature specification and category allowlist.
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
- [ ] Settings, diagnostic export, accessibility.
- [ ] Installer, uninstall and upgrade tests.
- [ ] Code signing and release pipeline.
- [ ] Full 1.0.0 verification report and release tag.

## Later — RASKOL Ultimate
Gaming profiles, advanced sensor support and explainable performance recommendations are future work, not 1.0.0.

## Next task
Review and merge the engineering reference library PR. Then establish Windows CI and the solution skeleton. Do not implement deletion logic before category spec, threat review and isolated test harness exist.
