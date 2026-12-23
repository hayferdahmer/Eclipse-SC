# Eclipse SC — system architecture

- **Status:** target architecture accepted; implementation not yet present.
- **Platform:** Windows 11 x64.
- **Current decision:** [ADR-0005](ADR/0005-tauri2-rust-typescript.md).

## Architectural style

A local-first desktop application built with Tauri 2, React/TypeScript and a Rust core. It is a modular monolith: one desktop application, one installer, no microservices and no cloud backend in 1.0.0.

The frontend is untrusted presentation code relative to the native host. All privileged operating-system interaction stays behind a small, explicit Rust command boundary. The Rust core validates inputs independently; hiding a UI control is never a security boundary.

## Technology baseline

| Area | Selected technology |
|---|---|
| Desktop runtime | Tauri 2 |
| Native core | Rust stable, Windows MSVC |
| UI | React + TypeScript + Vite |
| Styling | CSS variables + Tailwind CSS |
| Components | shadcn/ui selectively |
| Icons | Lucide |
| Charts | Recharts when needed |
| Settings | Versioned JSON, per-user |
| Rust tests | cargo test |
| Frontend tests | Vitest + Testing Library |
| E2E | Playwright |
| Windows installer | NSIS `.exe`, current-user installation |
| CI | GitHub Actions |

Versions and concrete dependency selections must be pinned and reviewed during implementation. No dependency is considered adopted solely because it appears in this architecture document.

## Runtime layers

### Frontend — `apps/desktop/src/`

- `app/`: application composition, router/navigation and page shell.
- `components/`: shared UI components and design primitives.
- `features/dashboard/`: system overview cards and charts.
- `features/system/`: OS and hardware summary.
- `features/startup/`: read-only startup inventory.
- `features/settings/`: theme, language and local preferences.
- `hooks/`: typed IPC and UI hooks.
- `lib/`: safe frontend utilities and DTO contracts.
- `styles/`: tokens, global styles and themes.

Frontend must not access arbitrary files, registry locations, shell commands or Windows APIs directly.

### Tauri host and Rust core — `apps/desktop/src-tauri/src/`

- `commands/`: narrow Tauri command handlers; validate inputs and return typed DTOs.
- `application/`: use cases and orchestration.
- `domain/`: platform-independent models and rules.
- `infrastructure/windows/`: Windows system-information adapters.
- `persistence/`: versioned local settings and safe serialization.
- `lib.rs` / `main.rs`: Tauri application setup and explicit command registration.

The command layer is an adapter, not a place for business logic. Domain code must not depend on Tauri, React, registry APIs or concrete Windows handles.

## IPC contract

Only commands required by an approved screen are registered. Commands use typed input/output DTOs, bounded payloads, explicit error types and cancellation/timeouts where appropriate. No generic `execute`, `run_command`, `read_file(path)`, `write_registry(path)` or equivalent escape hatch is allowed.

Tauri capabilities are scoped to the main window and only the APIs/plugins required by the implemented features. Do not enable broad filesystem, shell, process, updater or network permissions by default.

## 1.0.0 feature boundaries

- Dashboard and System: read-only OS, CPU, memory and disk information; unavailable metrics are represented explicitly.
- Startup: read-only inventory of explicitly supported startup entries. Do not infer that unknown entries are enabled or safe to change.
- Settings: theme, language and small local preferences in versioned JSON.
- About: product version and third-party notices.

No startup enable/disable, Cleaner, deletion, registry repair, service control, driver control, privileged broker, telemetry, account, cloud or payment feature is included.

## Local data

Settings are stored in the current user's application data directory using a versioned schema, atomic replacement where practical, and conservative defaults. Missing, corrupt or newer-version settings must not trigger broad cleanup or loss of unrelated user data. No SQLite in 1.0.0.

Do not store file contents, credentials, browser cookies, tokens or personal documents. Diagnostic exports are not part of the initial scope unless separately specified.

## Reliability and UX states

System collection is asynchronous and bounded. UI rendering must remain responsive. Every metric supports loading, available, unavailable and error states; stale values must be labelled with their collection time. Partial failure must not be represented as a healthy overall result.

## Packaging

Tauri bundles the desktop application into an NSIS installer. Initial distribution is per-user, without a mandatory UAC prompt. The installer must be tested for first install, relaunch, upgrade, uninstall and residual application data behavior on a clean Windows 11 x64 environment.
