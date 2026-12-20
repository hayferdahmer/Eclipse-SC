# Test strategy and quality gates

## Current baseline

The initial CI runs on a GitHub-hosted Windows runner and verifies restore, formatting, Release build and the MSTest suite. Baseline tests confirm the .NET 10 target/runtime; SystemOverview tests exercise use-case delegation, cancellation, and domain memory/disk calculations with deterministic in-memory data. These tests do not replace Windows adapter or Windows 11 client verification.

The hosted runner is a build gate, not a substitute for final Windows 11 client verification. Release candidates must also be exercised on the explicitly supported Windows 11 environment.

## Planned test layers

- Domain unit tests: policy and domain rules without Windows dependencies.
- Application unit tests: orchestration through fake ports, cancellation, exclusions, partial failures.
- Windows integration tests: isolated temporary directories and synthetic startup entries on supported Windows runners/VMs.
- Persistence tests: SQLite schema, migrations, rollback, corruption and retention.
- Architecture tests: dependency direction between projects.
- Security tests: traversal, junction/symlink/reparse points, long/Unicode paths, locked files, access denied, scan/delete race, malformed IPC, wrong user/session, oversized payload, unsupported protocol and broker allowlist.
- UI/E2E for 1.0.0: navigation, dashboard loading/error/unsupported states, startup inventory and approved rollback flows, settings, keyboard navigation and DPI.
- Cleaner scan/preview/confirmation/security UI tests are post-1.0.0 only and remain blocked by the separate Cleaner safety approvals.

## Cleaner matrix — future work only

The proposed isolated test environment is specified in [CLEANER_WINDOWS_HARNESS_SPEC.md](CLEANER_WINDOWS_HARNESS_SPEC.md). Its H-01–H-24 matrix is a design inventory, not implemented or passed tests.

No Cleaner test project, production code or destructive filesystem test is part of the current solution skeleton. Any future destructive integration test must run only against a fixture-owned synthetic sandbox, with outside-root sentinels and identity-checked teardown.

## Startup matrix — future work only

Each supported source/type; missing/malformed target; already enabled/disabled; cancel; backup before mutation; restore original value; write/verification failure; unknown/system/security entry remains untouched.

## CI gates

Restore; format check only (CI never rewrites source); Debug/Release build as appropriate; analyzers and dependency vulnerability review; unit + architecture tests; Windows integration/security tests; installer validation when available; publish test results and artifact provenance.

## Rules

Destructive tests never use real system directories or the host's real startup configuration. Flaky tests do not count as passing. Retry only known transient infrastructure failures while preserving the first result. Skipped tests are not passes. Critical/High security and data-loss defects block release.

## Release evidence

Commit SHA/tag; supported OS matrix; SDK/runtime; workflow links; test counts/skips; security review; installer/signature verification; known limitations.
