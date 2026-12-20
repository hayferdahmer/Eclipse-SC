# ADR-0001: .NET 10 + WPF modular monolith

- Status: Proposed
- Date: 2026-12-20

## Context
Eclipse SC — Windows desktop utility with native OS integration, dashboard and long-lived local codebase. 1.0.0 needs maintainable boundaries without premature distributed architecture.

## Decision proposal
C# / .NET 10 LTS and WPF + MVVM. Projects: Domain, Application, Windows Infrastructure, Persistence, Contracts, Desktop, and minimal privileged broker boundary. Feature-oriented folders live inside projects. WebView2 is not required in 1.0.0; add only if a concrete requirement justifies it.

## Alternatives
WinUI 3 / Windows App SDK is a valid future reassessment. WPF+WebView2 primary UI adds runtime/security surface without current need. Electron is a poor fit for a compact Windows utility. Microservices have no 1.0.0 use case.

## Consequences
Windows-only product; CI uses supported Windows runners; UI stays independent from use cases and OS adapters; framework/dependencies reassessed at major release planning.

## References
https://learn.microsoft.com/dotnet/desktop/wpf/introduction-to-wpf
https://learn.microsoft.com/dotnet/core/install/windows
