# Eclipse SC 1.0.0 — Release Scope

- **Status:** Approved scope; implementation not yet started.
- **Target platform:** Windows 11 x64.
- **Architecture:** Tauri 2 + Rust + React/TypeScript; see [ADR-0005](../architecture/ADR/0005-tauri2-rust-typescript.md).
- **Primary release objective:** deliver a polished, reliable desktop application and validate the complete per-user `.exe` installation lifecycle.

## Product promise

Eclipse SC 1.0.0 gives users a clear overview of their PC and a small set of safe, read-only system views. It must not claim to optimize, clean or modify Windows when it does not do so.

## Included features

### 1. Dashboard

- Windows version and basic device summary.
- CPU utilization, memory utilization and disk capacity/usage where reliable data is available.
- Clear loading, unavailable, stale and error states.
- Periodic refresh with bounded resource usage; no UI-thread blocking.

### 2. System

- Windows edition/version/build and architecture.
- Basic processor, memory and storage information available without elevation.
- Explicit unavailable/unknown state rather than fabricated values.

### 3. Startup Manager — read-only

- Enumerate only explicitly supported startup sources.
- Display publisher/target metadata only when it can be obtained reliably.
- Unknown or unsupported entries remain clearly marked as unknown.
- No enable/disable, delete, edit or repair action in 1.0.0.

### 4. Settings

- Theme preference.
- Language preference.
- Small local preferences stored as versioned JSON in the current user's application data directory.
- Safe fallback for missing or malformed settings.

### 5. About

- Product name and version.
- Third-party notices and license information.
- Basic support/project information.

### 6. Windows installer

- Tauri 2 NSIS `.exe` bundle.
- Per-user installation (`currentUser`) without mandatory UAC.
- Start menu shortcut and optional desktop shortcut.
- Verify install, first launch, relaunch, upgrade and uninstall.
- Test residual user settings behavior and document uninstall policy.
- SHA-256 for release artifacts; production signing is required before public distribution.

## Explicitly excluded

- Cleaner and all file deletion/cleanup operations, including temporary files and third-party caches.
- Registry cleaner, registry repair or arbitrary registry writes.
- Startup enable/disable or editing.
- RAM optimizer, memory purge, process killing or automatic app closing.
- Changes to pagefile, power plans, Defender, firewall, UAC, drivers, services, BCD or Windows Update.
- Overclocking, FPS booster, game profiles or automated performance tuning.
- Browser data, cookies, passwords, sessions, tokens or user documents.
- Persistent Windows service, privileged broker, driver or mandatory administrator mode.
- Accounts, cloud sync, remote control, telemetry by default, advertising, payments or subscription enforcement.
- SQLite until a concrete persistence requirement is approved.
- Features that are only visual mockups or return hard-coded/fabricated system data.

## Non-functional requirements

- Windows 11 x64; WebView2 runtime availability must be verified in packaging tests.
- UI remains responsive during system collection.
- Native operations are read-only and use least privilege.
- IPC commands are typed, narrow and validated.
- Keyboard navigation, visible focus, readable contrast and Windows DPI scaling.
- No network requirement for normal app use.
- Errors are visible and actionable; partial failures are not reported as success.

## Acceptance gates

1. Frontend and Rust core build from a clean checkout using pinned dependencies.
2. `cargo fmt --check`, `cargo clippy -- -D warnings`, `cargo test`, frontend tests and E2E checks pass.
3. Dashboard metrics are compared against Windows system tools on a Windows 11 x64 test machine; unsupported values are correctly represented.
4. Startup inventory is read-only and verified not to mutate system state.
5. UI review confirms visual hierarchy, loading/error/empty states, keyboard access and DPI behavior.
6. NSIS installer passes clean-machine install, first launch, relaunch, upgrade and uninstall checks.
7. Release artifact SHA-256, SBOM, dependency/license review and signing status are recorded.
8. No Critical/High security or data-loss defects remain open.

## Cleaner future gate

Cleaner remains Deferred and is not part of 1.0.0. Returning to it requires a separate product decision, approved category catalog, threat model, isolated harness and explicit authorization for implementation. Existing Cleaner documentation is not implementation approval.
