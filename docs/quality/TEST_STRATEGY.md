# Test strategy and quality gates

## Target test stack

- Rust unit and integration tests: built-in Rust test harness, `cargo test`.
- Rust static quality: `cargo fmt --check`; `cargo clippy -- -D warnings`.
- Frontend: Vitest + Testing Library; TypeScript typecheck and lint.
- Desktop E2E: Playwright on Windows for packaged/runtime scenarios.
- Installer: clean Windows 11 x64 VM or physical test machine.

Exact tool and dependency versions are pinned when the application scaffold is created. This document does not claim that the new tests or CI jobs already exist.

## Test layers

1. **Domain:** pure Rust policy and model behavior.
2. **Application:** orchestration, cancellation, bounded work, partial failure and error mapping using test doubles.
3. **Windows integration:** read-only OS, CPU, memory, disk and supported startup inventory providers on Windows.
4. **IPC/security:** command registration allowlist, invalid input, oversized result, denied capability and error serialization.
5. **Frontend unit/component:** rendering, state transitions, unavailable/error/loading states, accessibility labels and user interactions.
6. **E2E:** navigation, refresh, settings persistence, startup read-only behavior and About.
7. **Installer:** install, launch, relaunch, upgrade, uninstall, per-user permissions, WebView2 and residual settings policy.

## Critical invariants

- Startup inventory never changes registry values, files or scheduled tasks.
- No cleanup/deletion operation exists in 1.0.0.
- No arbitrary shell, process, filesystem or registry command can be invoked from frontend input.
- Missing/corrupt settings never trigger deletion of unrelated data.
- Unavailable metrics are not replaced with fabricated values or silently treated as zero.
- UI remains responsive when Windows providers fail or take longer than expected.
- Tests do not mutate the host's real startup configuration.

## Windows verification

Hosted CI is not a substitute for target-machine testing. Record Windows edition/build, architecture, app commit, installer hash, WebView2 state, test steps, observed results and logs. Verify reported metrics against Windows tools. Test a clean user profile and a non-administrator account.

## Cleaner — future only

The existing Cleaner design review, catalog, threat model and harness specification are historical/future research. No Cleaner tests, destructive filesystem tests or production deletion code are part of 1.0.0. A future proposal requires separate approval and isolated fixture-owned test environments.
