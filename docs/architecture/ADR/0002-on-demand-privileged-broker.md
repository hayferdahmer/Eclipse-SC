# ADR-0002: On-demand privileged broker

- Status: Superseded for 1.0.0 by [ADR-0005](0005-tauri2-rust-typescript.md)
- Originally accepted: 2026-12-20
- Superseded: 2026-12-23

## Historical context

The earlier .NET design considered an on-demand privileged broker as a possible boundary for operations that might require elevation.

## Historical decision

A broker was not included in the initial skeleton. The earlier document described constraints that a future broker would have to satisfy if a separately approved operation required it.

## Current decision

The approved Eclipse SC 1.0.0 scope does not include operations requiring elevation. There is no privileged broker, Windows service, elevated helper, named-pipe protocol, or installer-wide administrator requirement in the active architecture.

The desktop application runs with the current user's normal permissions. If a future feature genuinely requires elevation, it needs a separate product decision, threat model, ADR, and explicit user consent. Do not implement a broker pre-emptively.
