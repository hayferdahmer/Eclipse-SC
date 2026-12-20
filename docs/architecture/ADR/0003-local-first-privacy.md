# ADR-0003: Local-first and no default telemetry

- Status: Proposed
- Date: 2026-12-20

## Context
A maintenance utility can observe file paths, installed software and device characteristics. Such information can be sensitive and is not required for core cleaning.

## Decision proposal
Settings, history and diagnostics are local. No account, cloud sync, advertising SDK or telemetry is required for 1.0.0. Any future data upload must be opt-in, documented, data-minimized and separately approved.

## Consequences
No backend service in 1.0.0. Diagnostic export is previewable and redacts paths by default. Logs exclude file contents, credentials and secrets.
