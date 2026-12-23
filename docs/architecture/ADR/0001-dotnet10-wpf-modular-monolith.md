# ADR-0001: .NET 10 + WPF modular monolith

- Status: Superseded by [ADR-0005](0005-tauri2-rust-typescript.md)
- Originally accepted: 2026-12-20
- Superseded: 2026-12-23

## Historical context

Eclipse SC was initially planned as a Windows desktop application using C# / .NET 10 and WPF + MVVM. The initial repository skeleton and WPF prototype were created against that decision.

## Historical decision

The original decision selected a .NET modular monolith with WPF desktop UI, Domain/Application layers, Windows and Persistence infrastructure adapters, and GitHub Actions.

## Supersession

The product direction was reconsidered before a stable application release. The approved 1.0.0 platform is Tauri 2 + Rust + React/TypeScript. The WPF/.NET code is retained under `archive/wpf-prototype/` for reference only and is not part of the active build, release, or architecture.

This ADR remains in history to explain why the repository contains archived .NET files. It must not be used as current implementation guidance.
