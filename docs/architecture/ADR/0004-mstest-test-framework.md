# ADR-0004: MSTest test framework

- Status: Superseded by [ADR-0005](0005-tauri2-rust-typescript.md)
- Originally accepted: 2026-12-20
- Superseded: 2026-12-23

## Historical context

The original C#/.NET skeleton used MSTest for baseline tests.

## Historical decision

MSTest was selected for the .NET solution.

## Supersession

The active stack is Tauri 2 + Rust + React/TypeScript. Rust tests use the built-in test harness and `cargo test`; frontend tests use Vitest + Testing Library; browser-level UI flows use Playwright. MSTest remains relevant only to the archived WPF/.NET prototype.
