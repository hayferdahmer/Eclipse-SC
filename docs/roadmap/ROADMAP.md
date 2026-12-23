# Eclipse SC roadmap

> **Last updated:** 2026-12-23. The Tauri 2 + Rust + TypeScript architecture is approved and the documentation migration is being established in `main`. The new desktop application has not yet been implemented.

## Phase 0 — Product and architecture foundation

- [x] Product vision and 1.0.0 safety boundaries.
- [x] Cleaner excluded from 1.0.0.
- [x] Local-first privacy principles and asset licensing policy.
- [x] ADR-0005: Tauri 2 + Rust + React/TypeScript accepted.
- [ ] Complete documentation consistency pass and verify all internal links.
- [ ] Pin and review initial Rust/npm dependencies before adding them.
- [ ] Define Windows 11 x64 development and clean-machine verification baseline.

## Phase 1 — Tauri application foundation

- [ ] Create `apps/desktop` using Tauri 2, Rust stable/MSVC, React, TypeScript and Vite.
- [ ] Establish strict TypeScript, ESLint/formatting and Rust quality gates.
- [ ] Create minimal Tauri capabilities and explicit typed command registration.
- [ ] Implement application shell and navigation with realistic loading/empty/error states.
- [ ] Add Vitest + Testing Library and `cargo test` baseline.
- [ ] Add Playwright smoke tests for desktop navigation.

## Phase 2 — Visual prototype

- [ ] Implement graphite visual foundation, restrained burgundy accent, typography, spacing and component tokens.
- [ ] Build Dashboard, System, Startup (read-only), Settings and About screens.
- [ ] Review the design at common Windows resolutions and DPI scales.
- [ ] Verify keyboard navigation, focus states, contrast and reduced-motion behavior.
- [ ] Register every third-party asset and font in `ASSET_REGISTER.md` after license verification.

## Phase 3 — Read-only Windows core

- [ ] Implement OS/device information provider in Rust.
- [ ] Implement CPU, memory and disk metrics with explicit unavailable/error states.
- [ ] Implement supported Startup inventory without mutation.
- [ ] Add bounded refresh, cancellation and failure isolation.
- [ ] Compare reported values with Windows tools on Windows 11 x64.
- [ ] Confirm no elevation is requested.

## Phase 4 — Local settings and packaging

- [ ] Versioned JSON settings with safe fallback and atomic write behavior.
- [ ] NSIS per-user `.exe` installer.
- [ ] Verify install, first run, relaunch, upgrade and uninstall on a clean Windows 11 x64 machine.
- [ ] Confirm WebView2 behavior and document prerequisites.
- [ ] Add release artifact checksum, SBOM and signing verification.

## Phase 5 — 1.0.0 release candidate

- [ ] Full Rust/frontend/E2E suite green on exact release commit.
- [ ] Security, dependency and license review.
- [ ] Accessibility and DPI review.
- [ ] Clean-machine installation report.
- [ ] Known limitations, changelog and release notes.
- [ ] Signed public production artifact and SHA-256.

## Deferred / excluded

- Cleaner and all deletion operations: Deferred, not part of 1.0.0.
- Startup mutation: excluded from 1.0.0.
- SQLite: only after a demonstrated persistence need.
- Accounts, cloud, telemetry, advertising, payments and subscription enforcement: not in 1.0.0.
- Privileged broker, Windows service and drivers: not in 1.0.0.
- Game profiles, FPS booster and automatic tuning: future product discussion only.

## Scope and status rules

A directory, interface, mockup or documentation item does not prove implementation. Mark work Verified only with tests and evidence from the target environment. Never report a clean Windows installation or signed release unless it was actually performed and recorded.
