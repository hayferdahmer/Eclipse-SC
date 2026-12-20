# Initial Windows CI verification

- Date: 2026-12-20
- Pull request: [#2 — .NET 10 solution and Windows CI](https://github.com/hayferdahmer/Eclipse-SC/pull/2)
- Verified commit: `774a34b8564854617deb97fb18efc6f77e509b87`
- Workflow: [Eclipse SC CI, run #2](https://github.com/hayferdahmer/Eclipse-SC/actions/runs/50622802380)
- Runner: GitHub-hosted `windows-latest`
- SDK setup: .NET 10.x; SDK selection governed by `global.json` (10.0.100 baseline with latestFeature roll-forward)
- Artifact: `eclipsesc-test-results`, ID `17364817506`

## Results

| Gate | Result | Evidence |
|---|---|---|
| Checkout | PASS | Workflow job completed |
| .NET SDK setup | PASS | Workflow job completed |
| Restore | PASS | All seven projects restored |
| Format verification | PASS | `dotnet format EclipseSC.sln --verify-no-changes --no-restore` |
| Release build | PASS | 0 warnings, 0 errors |
| Baseline tests | PASS | 2 passed, 0 failed, 0 skipped |
| TRX artifact upload | PASS | Artifact finalized successfully |

## What this proves

- The solution is recognized by the .NET SDK.
- All initial projects restore and compile in Release configuration on the hosted Windows runner.
- The initial MSTest project is discovered and executed on .NET 10.
- Formatting verification is non-mutating and passes.
- CI result artifact upload works using actions/upload-artifact v6.

## What this does not prove

- It is not a Windows 11 client compatibility certification. The hosted runner is a CI environment, not the final supported client test matrix.
- It does not validate any Cleaner, Startup Manager, persistence, monitoring or privileged operation. Those features are not implemented.
- The two baseline tests only assert the test assembly target framework and runtime major version; they are not product behavior tests.
- No cleanup categories, threat model, destructive filesystem test harness or file deletion code was added.

## Acceptance

**PASS — initial solution/CI baseline only.** Feature work remains gated by the product roadmap and its safety requirements.
