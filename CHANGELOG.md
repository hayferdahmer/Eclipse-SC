# Changelog

User-visible changes are recorded here. Format follows Keep a Changelog; versions follow Semantic Versioning.

## [Unreleased]

- Approved and documented migration to Tauri 2 + Rust + React/TypeScript.
- Replaced the active architecture, repository layout, 1.0.0 release scope, roadmap, security model, test strategy and design-system implementation guidance.
- Preserved the former WPF/.NET skeleton under `archive/wpf-prototype/`; it is no longer part of the active build.
- Added the initial React/TypeScript/Vite desktop shell and Tauri 2 Rust host.
- Added a typed native `get_app_info` command, minimal capability configuration and explicit unavailable states for unimplemented system metrics.
- Added initial Rust and frontend unit tests plus GitHub Actions frontend and Windows/NSIS checks.
- No Windows system telemetry providers or production installer lifecycle verification are complete yet.
