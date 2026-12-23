# Eclipse SC roadmap

> **Last updated:** 2026-12-24. Tauri 2 + Rust + React/TypeScript scaffold is present in `main`; automated verification is pending the first GitHub Actions run.

## Phase 0 — Product and architecture foundation

- [x] Product vision and 1.0.0 safety boundaries.
- [x] Cleaner excluded from 1.0.0.
- [x] Local-first privacy principles and asset licensing policy.
- [x] ADR-0005: Tauri 2 + Rust + React/TypeScript accepted.
- [x] Documentation migration and repository structure alignment.
- [x] Minimal Tauri/React/Rust application scaffold committed.
- [ ] Verify first CI run and resolve actual build/test findings.
- [ ] Commit generated npm and Cargo lockfiles after reviewing dependency resolution.
- [ ] Define Windows 11 x64 development and clean-machine verification baseline.

## Phase 1 — Tauri application foundation

- [x] Create `apps/desktop` using Tauri 2, Rust stable/MSVC, React, TypeScript and Vite.
- [x] Establish TypeScript check, Vitest, Rust fmt/clippy/test CI gates.
- [x] Create minimal Tauri capabilities and explicit typed command registration.
- [x] Create application shell and navigation with explicit not-yet-implemented states.
- [ ] Add React component tests and Playwright desktop smoke tests.
- [ ] Verify Windows native build and NSIS bundle in GitHub Actions.

## Phase 2 — Visual prototype

- [x] Establish first graphite visual foundation and restrained burgundy accent.
- [ ] Complete Dashboard, System, Startup (read-only), Settings and About screen designs.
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
