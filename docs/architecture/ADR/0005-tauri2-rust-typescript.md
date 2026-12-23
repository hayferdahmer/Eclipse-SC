# ADR-0005: Tauri 2 + Rust + TypeScript desktop architecture

- Status: Accepted
- Date: 2026-12-23
- Supersedes: ADR-0001 for the active product platform; ADR-0002 for 1.0.0 privilege model; ADR-0004 for testing.

## Context

Eclipse SC is a Windows desktop utility. The first release should be simple, visually polished, safe by default, and straightforward to install and test as a Windows `.exe`. The earlier WPF/.NET skeleton was not a released product and introduced a heavier UI/application structure than required for the first usable version.

The product needs a modern desktop UI while retaining a narrow, auditable native boundary for Windows system information. The application is local-first and does not require a cloud backend.

## Decision

Adopt the following stack for the active 1.0.0 implementation:

- **Desktop runtime:** Tauri 2.
- **Native core:** Rust stable, Windows MSVC toolchain.
- **Frontend:** React + TypeScript + Vite.
- **Styling:** CSS variables and Tailwind CSS; shadcn/ui components may be adopted selectively after review.
- **Icons:** Lucide.
- **Charts:** Recharts only where they materially improve system telemetry presentation.
- **Local preferences:** versioned JSON settings in the current user's application data directory. Do not add SQLite until a concrete persistence requirement justifies it.
- **Rust quality:** `cargo fmt --check`, `cargo clippy -- -D warnings`, `cargo test`.
- **Frontend quality:** Vitest + Testing Library; Playwright for end-to-end flows.
- **Packaging:** Tauri bundling with NSIS `.exe`; initial installer is per-user (`currentUser`) and must not require elevation.

Exact crate/npm package versions are selected and pinned during implementation after compatibility, maintenance, security and license review. This ADR does not imply that dependencies are already installed.

## Architecture boundaries

1. React owns presentation, navigation, local view state, accessibility and rendering.
2. Tauri IPC exposes only explicitly registered, typed commands with validated arguments and bounded results.
3. Rust application services orchestrate use cases and map platform errors into stable DTOs.
4. Rust domain types express product rules without depending on UI or Windows APIs.
5. Windows infrastructure obtains only the read-only system information required by the approved release scope.
6. Local persistence stores small settings only; it must use safe defaults and tolerate missing or malformed settings without destructive recovery.
7. No arbitrary shell, PowerShell, executable, command-line, filesystem-path or registry-path execution is exposed to the frontend.

## Privilege and privacy

The app runs as the current user without elevation. No persistent service, privileged broker, remote control, account system, telemetry, advertising or cloud dependency is part of 1.0.0. Tauri capabilities and plugin permissions are restricted to the main application window and the minimum operations actually used.

## Consequences

- The repository is organized around `apps/desktop/` with a React frontend and `src-tauri/` Rust core.
- The old WPF/.NET prototype is moved to `archive/wpf-prototype/` and excluded from active CI and release packaging.
- 1.0.0 remains read-only for Startup Manager; no startup mutation or cleanup operation is authorized.
- Installer validation on a clean Windows 11 x64 machine is a release gate.
- A polished UI prototype is an early implementation milestone, not a claim that UI work is already complete.

## Alternatives considered

- **WPF + .NET 10:** technically viable, but superseded before product release.
- **Slint + Rust:** viable native UI option, but Tauri offers a web UI ecosystem and faster iteration for the planned visual design.
- **Electron:** not selected because Tauri provides a narrower native integration boundary and a smaller desktop runtime profile.
- **SQLite from day one:** rejected as unnecessary until the app has durable structured history or another demonstrated persistence requirement.

## Revisit when

Revisit only if Tauri 2 cannot satisfy a documented Windows capability, accessibility requirement, distribution constraint, or measured performance target. Do not switch frameworks based on preference alone.
