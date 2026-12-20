# 1.0.0 release-readiness audit

> Audit date: 2026-12-20  
> Audited baseline: `main` at `108bdb1ac5c9fb69e49681e18464c994bf459ec7`  
> Related safety design: [PR #3](https://github.com/hayferdahmer/Eclipse-SC/pull/3), still Draft  
> Result: **Not release-ready. No production feature is implemented.**  
> This document is a factual readiness assessment and execution plan. It does not approve scope changes, Cleaner implementation, a merge, or a release.

## 1. Executive decision

A public Eclipse SC 1.0.0 release cannot responsibly be produced from the audited repository state today.

The repository currently contains:
- a .NET 10 / WPF solution skeleton;
- an empty/minimal WPF application shell;
- project boundaries for Domain, Application, Contracts and Windows/Persistence infrastructure;
- one baseline test project with two environment-baseline tests;
- a Windows CI workflow that restores, verifies formatting, builds Release, runs tests and uploads TRX.

The repository does **not** contain implemented system overview, monitoring, Cleaner, Startup Manager, settings persistence, activity/reporting, installer, release packaging, signing workflow or product-level tests. The baseline CI passing is not product verification.

The correct immediate goal is to remove ambiguity, freeze a truthful 1.0.0 scope and execute feature slices in dependency order. A calendar deadline must not override data-loss, security, rollback or release-integrity gates.

## 2. Verified baseline

| Area | Observed state | Release implication |
|---|---|---|
| Solution / architecture | Six product projects plus baseline tests exist | Foundation only |
| Desktop | Minimal WPF startup/window files; no navigation or feature UI | Shell must be implemented |
| Domain / Application | Project files only in the audited tree | No use cases or domain behavior |
| Windows infrastructure | Project file only | No OS/system adapters |
| Persistence | Project file only; no SQLite package/provider | No durable settings/history |
| Tests | Two baseline runtime/target-framework tests | No feature, security, UI or persistence coverage |
| CI | Restore, format, Release build, tests, TRX upload | Build gate only |
| Cleaner safety | Draft catalog, threat model and harness spec in PR #3 | Design not approved; no implementation |
| Startup Manager | No implementation or rollback tests | Not releasable |
| Packaging | No publish/package/installer workflow | No user-ready distribution |
| Signing | No configured signing/release provenance | Public production artifact not ready |
| Branch protection | Not verified; prior API read returned 403 | Do not claim required checks are enforced |
| Client verification | Hosted Windows runner only | No disposable Windows 11 client/VM evidence |

## 3. Blocking inconsistencies and decisions

### 3.1 Cleaner scope conflict

`docs/product/RELEASE_1.0.0_SCOPE.md` currently lists cleanup of the current user's temporary files as a 1.0.0 must-have. PR #3's catalog explicitly leaves CAND-01 Deferred and states that no category is approved for deletion.

These statements cannot both remain true.

**Safe default pending explicit product decision:** CAND-01 remains Deferred; no Cleaner deletion category is enabled or advertised. The release scope must be revised before implementation planning is treated as approved. Do not silently downgrade the safety requirements or infer approval from a passing documentation CI run.

### 3.2 Platform support

The release target should be Windows 11 x64. .NET 10's current Windows support table lists Windows 10 only for specified LTSC/Enterprise releases, not general Windows 10 Home/Pro. Any broader Windows 10 claim requires a separately defined and tested support matrix.

### 3.3 Runtime and deployment

.NET 10 is LTS. The application still needs an explicit deployment decision:
- framework-dependent versus self-contained;
- folder deployment versus single-file;
- installer/update channel and uninstall behavior;
- artifact hash and provenance;
- code-signing certificate and timestamping for a public production release.

Do not turn on trimming, Native AOT or single-file publishing merely to reduce size. WPF compatibility and runtime behavior must be verified for the selected publishing mode. A self-contained build also needs a deliberate security-update strategy because its bundled runtime is not automatically replaced by a machine-wide runtime update.

## 4. Recommended 1.0.0 delivery boundary

The following is a proposal for a review, not an approved scope change.

**Core 1.0.0 product**
1. WPF shell, navigation, theme, loading/error/empty states, DPI and keyboard accessibility.
2. Dashboard with truthful OS, CPU, memory and disk information, including unavailable/unsupported states.
3. Startup inventory limited to explicitly supported sources. Mutation only if backup, restore and verification are complete.
4. Local settings, privacy controls, bounded logs and diagnostic export with path redaction.
5. Activity/history only for operations that actually exist and whose outcomes can be recorded reliably.

**Cleaner**
- Exclude destructive cleanup from 1.0.0 unless the catalog, threat model and harness are explicitly approved, the harness is implemented and passes on a disposable Windows 11 environment, the implementation is separately authorized, and the complete adversarial matrix passes.
- If the user chooses to keep CAND-01 Deferred, do not show a fake scan, simulated freed-space number or disabled feature presented as available functionality.
- Do not replace it with third-party app caches, Downloads, browser data, game data, Windows servicing data or other broader categories.

**Never add to 1.0.0 to meet a date**
Registry repair, RAM optimization, service/driver changes, system-wide elevated cleanup, permanent service, automatic background deletion, cloud account/telemetry, game booster, or undocumented cleanup targets.

## 5. Execution order and release gates

### Gate A — product and safety decisions
- Resolve the conflict between release scope and cleanup catalog.
- Review PR #3 catalog, threat model and harness specification individually.
- Preserve CAND-01 as Deferred unless the user explicitly chooses otherwise and evidence supports approval.
- Freeze the supported OS/runtime matrix and the exact 1.0.0 feature list.
- Record all decisions as ADRs or product-scope changes.

### Gate B — application foundation
- Implement composition root and dependency injection.
- Implement MVVM shell, navigation and design tokens.
- Add global exception boundaries, structured local logging and cancellation conventions.
- Add architecture tests for dependency direction.
- Add UI tests for navigation, startup failure and DPI/accessibility basics.

### Gate C — system overview
- Define contracts for OS, CPU, memory and volume data.
- Implement Windows adapters with explicit unavailable/error states.
- Add unit and Windows integration tests.
- Verify that monitoring is read-only and does not require elevation.

### Gate D — Startup Manager
- Inventory official supported startup sources and exact entry types.
- Implement read-only enumeration first.
- Add mutation only for an allowlisted type with a durable pre-change snapshot, rollback and post-change verification.
- Test malformed/missing targets, ACL denial, cancellation, restore and unknown/system/security entry preservation.

### Gate E — Cleaner (conditional)
- Do not start implementation until all safety approval gates are satisfied.
- Implement the isolated harness before production deletion code.
- Complete teardown safety, adversarial fixtures and disposable Windows 11 VM verification.
- Approve one narrowly scoped category at a time; no category inherits approval from another.
- Require same-object mutation evidence; otherwise skip. Never use a path-based fallback.
- Run the full negative/security matrix and publish evidence.

### Gate F — persistence, diagnostics and UX hardening
- Add SQLite only when the settings/history requirements and migration/rollback strategy are defined.
- Test migrations, corruption handling, retention, cancellation and partial failures.
- Verify export preview, path redaction, privacy defaults and local-only storage.
- Complete keyboard navigation, focus visibility, contrast and screen-reader labels.

### Gate G — distribution and release
- Choose and document the publishing mode.
- Produce a clean win-x64 Release artifact from a tagged commit.
- Verify installation, first launch, upgrade, repair if supported, uninstall and user-data retention.
- Sign and timestamp public production binaries; verify signature after packaging.
- Generate SHA-256 checksums, release notes, SBOM/dependency inventory and artifact provenance.
- Test on a disposable supported Windows 11 x64 machine without developer tools installed.
- Publish a release verification report with exact commit, SDK/runtime, OS build, test counts, skipped tests, artifact hashes and known limitations.
- Create the 1.0.0 tag only after all release gates pass.

## 6. Required automated gates

The current CI is insufficient for release. Extend it in small, independently verifiable changes:
- restore and format verification;
- Release build;
- unit and architecture tests;
- Windows integration tests with isolated fixtures;
- dependency vulnerability/license review;
- publish artifact build;
- installer/package validation;
- artifact hash and signature verification;
- test-result and provenance artifacts.

Do not make tests pass by suppressing warnings, skipping security cases, or retrying unknown failures. Infrastructure retries must preserve the first failure and its logs.

## 7. Release acceptance checklist

- [ ] Product scope and supported OS matrix approved.
- [ ] No contradiction between feature claims and implemented behavior.
- [ ] No open Critical/High security or data-loss defects.
- [ ] All advertised features implemented and tested.
- [ ] Startup rollback proven, if Startup mutation is included.
- [ ] Cleaner safety gates fully passed, if Cleaner deletion is included.
- [ ] CI green on the exact release commit.
- [ ] Windows 11 x64 clean-machine verification complete.
- [ ] Installer, upgrade and uninstall verified.
- [ ] Signing and checksum verification complete for public production.
- [ ] Privacy, accessibility and diagnostics review complete.
- [ ] README, changelog, known limitations and release report synchronized.
- [ ] Release tag points to the verified commit.

## 8. Source references

- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy).
- [Install .NET on Windows — supported OS matrix](https://learn.microsoft.com/dotnet/core/install/windows).
- [.NET application publishing overview](https://learn.microsoft.com/dotnet/core/deploying/).
- [Single-file deployment](https://learn.microsoft.com/dotnet/core/deploying/single-file/overview).
- [Windows app distribution choices](https://learn.microsoft.com/windows/apps/package-and-deploy/choose-distribution-path).
- [Cleaner safety design PR #3](https://github.com/hayferdahmer/Eclipse-SC/pull/3).

## 9. Status

This audit is documentation-only. It does not implement features, approve CAND-01, authorize Cleaner code, change the default branch, merge PR #3, create a release tag, or claim 1.0.0 is ready.
