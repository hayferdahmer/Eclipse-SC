> **Historical audit — superseded by the Tauri migration (2026-12-23).** This report records the .NET 10/WPF baseline as it existed on 2026-12-20. Its historical observations and CI evidence remain valid for that archived baseline only. It is not the current 1.0.0 architecture, release plan or readiness assessment. The active platform and scope are [ADR-0005](../architecture/ADR/0005-tauri2-rust-typescript.md), [Release Scope](../product/RELEASE_1.0.0_SCOPE.md) and [Roadmap](../roadmap/ROADMAP.md). Do not execute its .NET-specific implementation plan as current work.

# 1.0.0 release-readiness audit

> Audit date: 2026-12-20  
> Audited baseline: `main` at `108bdb1ac5c9fb69e49681e18464c994bf459ec7`  
> Related safety design: [PR #3](https://github.com/hayferdahmer/Eclipse-SC/pull/3), still Draft  
> Product decision: **CAND-01 Deferred; all file-cleanup/deletion functionality excluded from 1.0.0.**  
> Result: **Not release-ready. No production feature is implemented.**

## 1. Executive decision

A public Eclipse SC 1.0.0 release cannot responsibly be produced from the audited repository state today. The user has resolved the Cleaner scope conflict: 1.0.0 will ship without file cleanup or deletion. CAND-01 remains Deferred; it is not an implicit future implementation authorization.

The repository currently contains:
- a .NET 10 / WPF solution skeleton;
- a minimal WPF application shell;
- project boundaries for Domain, Application, Contracts and Windows/Persistence infrastructure;
- one baseline test project with two environment-baseline tests;
- a Windows CI workflow that restores, verifies formatting, builds Release, runs tests and uploads TRX.

The repository does **not** contain implemented system overview, monitoring, Startup Manager, settings persistence, activity/reporting, installer, release packaging, signing workflow or product-level tests. The baseline CI passing is not product verification.

The release strategy is now explicit: deliver the useful, non-destructive core first; do not rush a Cleaner into 1.0.0. A calendar deadline must not override data-loss, rollback, security or release-integrity gates.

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
| Cleaner safety | Draft catalog, threat model and harness spec in PR #3 | Design review artifacts only; no implementation |
| Startup Manager | No implementation or rollback tests | Not releasable |
| Packaging | No publish/package/installer workflow | No user-ready distribution |
| Signing | No configured signing/release provenance | Public production artifact not ready |
| Branch protection | Not verified; prior API read returned 403 | Do not claim required checks are enforced |
| Client verification | Hosted Windows runner only | No disposable Windows 11 client/VM evidence |

## 3. 1.0.0 product boundary after the Cleaner decision

The user explicitly confirmed on 2026-12-20 that CAND-01 remains Deferred and all file cleanup/deletion is excluded from 1.0.0. The remaining core feature list below reflects the existing release scope; it is not evidence that those features are implemented or individually re-approved in this review.

**Included product direction**
1. WPF shell, MVVM/navigation, approved theme, loading/error/empty states, DPI and keyboard accessibility.
2. Dashboard with truthful OS, CPU, memory and disk information, including unavailable/unsupported states.
3. Startup inventory limited to explicitly supported sources. Mutation only if backup, restore and verification are complete.
4. Local settings, privacy controls, bounded logs and diagnostic export with path redaction.
5. Activity/history only for operations that actually exist and whose outcomes can be recorded reliably.
6. Release packaging, installation/update/uninstall verification, signing and artifact integrity evidence.

**Cleaner decision — approved exclusion**
- CAND-01 (current user's temporary directory): **Deferred; excluded from 1.0.0**.
- CAND-02 (Eclipse SC-owned transient workspace): not implemented; no cache/workspace will be created merely to make cleanup possible.
- CAND-03 (third-party application temp data): Rejected for 1.0.0.
- No file deletion or cleanup feature is part of 1.0.0. Do not show a fake scan, simulated freed-space number or disabled Cleaner as an available feature.
- No substitute category may be added (Downloads, browser data, game data, Windows servicing data or other application caches).
- Any post-1.0.0 Cleaner proposal requires a new product decision, approved category catalog, threat model, harness, disposable Windows 11 VM evidence and separate implementation authorization.

**Never add to 1.0.0 to meet a date**
Registry repair, RAM optimization, service/driver changes, system-wide elevated cleanup, permanent service, automatic background deletion, cloud account/telemetry, game booster or undocumented system modifications.

## 4. Platform and deployment decisions still required

The release target should be Windows 11 x64. .NET 10's current Windows support table lists Windows 10 only for specified LTSC/Enterprise releases, not general Windows 10 Home/Pro. Any broader Windows 10 claim requires a separately defined and tested support matrix.

.NET 10 is LTS. The application still needs an explicit deployment decision:
- framework-dependent versus self-contained;
- folder deployment versus single-file;
- installer/update channel and uninstall behavior;
- artifact hash and provenance;
- code-signing certificate and timestamping for a public production release.

Do not turn on trimming, Native AOT or single-file publishing merely to reduce size. WPF compatibility and runtime behavior must be verified for the selected publishing mode. A self-contained build also needs a deliberate security-update strategy because its bundled runtime is not automatically replaced by a machine-wide runtime update.

## 5. Execution order and release gates

### Gate A — product and safety decisions
- [x] Resolve Cleaner conflict: all file cleanup/deletion excluded from 1.0.0; CAND-01 Deferred.
- [ ] Review PR #3 catalog, threat model and harness specification individually. This does not block the non-Cleaner 1.0.0 scope, but remains mandatory before any future Cleaner work.
- [ ] Freeze supported OS/runtime matrix and remaining exact 1.0.0 feature requirements.
- [ ] Record technical decisions as ADRs/product scope changes.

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

### Gate E — Cleaner (post-1.0.0 only; separately authorized)
- No Cleaner implementation is planned for 1.0.0.
- Before any future implementation, review and approve the category catalog, threat model and harness.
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

## 6. Deep review of the engineering baseline

The following are not current build failures; they are release-hardening gaps found by inspecting the solution, project files and workflow.

| Finding | Current evidence | Required follow-up |
|---|---|---|
| Analyzer baseline can drift | `global.json` allows `latestFeature`; `Directory.Build.props` uses `AnalysisLevel=latest` | Pin a deliberate .NET 10 SDK feature band and analyzer baseline for release branches; update only through a reviewed SDK-upgrade change. |
| CI is not a publish test | Workflow restores, format-checks, builds and tests; it does not run `dotnet publish` or produce a deployable app artifact | Add a win-x64 publish job and verify the actual output, not only compilation. |
| No explicit package security gate | Central package management is present, but CI has no explicit dependency vulnerability/license report artifact | Add NuGet vulnerability review and dependency inventory/SBOM generation; define handling for advisories and transitive packages. |
| Runner is mutable | Workflow uses `windows-latest` | Keep this for general CI, but record runner OS/build and perform release verification on a disposable, explicitly supported Windows 11 x64 client. |
| Architecture projects are mostly empty | Product project files exist, but source tree contains only the minimal WPF shell and baseline test | Build vertical slices; do not treat project boundaries or planned use cases as implemented features. |
| No UI or product tests | The two tests assert target framework and runtime major version only | Add feature tests alongside each slice: view-model/application tests, Windows integration tests, UI/E2E and rollback tests. |
| No installer/update validation | No packaging or installer project/workflow exists | Select distribution mechanism and verify install, first launch, upgrade, uninstall and user-data retention on a clean machine. |
| No signing/provenance pipeline | No configured signing step, checksum generation or release provenance artifact | Establish certificate custody, timestamping, signature verification, SHA-256, SBOM and release provenance before public distribution. |
| License is undecided | Root README explicitly says no license has been selected | Decide distribution/license terms and include required third-party notices before public binary/source distribution. |
| App identity and manifest are not release-defined | Desktop project has no explicit publish RID/version metadata or declared application-manifest policy | Define product/file versioning, app identity, execution level (unelevated), DPI awareness and Windows compatibility manifest; verify generated output. |
| Product acceptance details remain incomplete | Scope names feature areas but does not yet define all metric semantics, exact Startup source/type allowlist, language/localization behavior or diagnostic retention | Write feature-level acceptance criteria before implementation; do not infer unspecified behavior in code. |
| Branch protection is unverified | Earlier branch-protection API read returned 403 | Configure required checks in GitHub settings and verify them from repository settings; do not infer enforcement from a green run. |

### Build configuration observations

- The project dependency direction is consistent with the intended modular-monolith boundary: Domain has no project references; Application references Domain/Contracts; infrastructure references Application; Desktop is the composition root.
- WPF Desktop targets `net10.0-windows`, while the solution currently builds Any CPU. The release pipeline must explicitly publish and test the intended `win-x64` artifact.
- Central package management currently pins only MSTest and Microsoft.NET.Test.Sdk. No product/runtime packages have been added, which is appropriate for the skeleton; do not add DI, logging, SQLite or broker dependencies until a feature slice requires them.
- `TreatWarningsAsErrors`, nullable reference types and deterministic build are good baseline choices. They need a stable SDK/analyzer policy so future SDK roll-forward does not silently change the warning baseline.
- GitHub Actions use major-version action tags. For a public production release pipeline, review action pinning/update automation and least-privilege permissions as a supply-chain hardening task.
- The current WPF shell has no explicit composition root, global exception boundary, application manifest policy or UI automation coverage. These are shell implementation requirements, not defects in the intentionally minimal skeleton.

These findings are planning requirements, not evidence that the current baseline CI failed. Do not combine them into one broad infrastructure rewrite; address them in small changes with their own verification.

## 7. Required automated gates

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

## 8. Release acceptance checklist

- [ ] Product scope and supported OS matrix approved.
- [ ] No contradiction between feature claims and implemented behavior.
- [ ] No open Critical/High security or data-loss defects.
- [ ] All advertised features implemented and tested.
- [ ] Startup rollback proven, if Startup mutation is included.
- [ ] CI green on the exact release commit.
- [ ] Windows 11 x64 clean-machine verification complete.
- [ ] Installer, upgrade and uninstall verified.
- [ ] Signing and checksum verification complete for public production.
- [ ] Privacy, accessibility and diagnostics review complete.
- [ ] README, changelog, known limitations and release report synchronized.
- [ ] Release tag points to the verified commit.
- [ ] Cleaner is explicitly absent from 1.0.0 feature claims and UI.

## 9. Source references

- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy).
- [Install .NET on Windows — supported OS matrix](https://learn.microsoft.com/dotnet/core/install/windows).
- [.NET application publishing overview](https://learn.microsoft.com/dotnet/core/deploying/).
- [Single-file deployment](https://learn.microsoft.com/dotnet/core/deploying/single-file/overview).
- [Windows app distribution choices](https://learn.microsoft.com/windows/apps/package-and-deploy/choose-distribution-path).
- [Cleaner safety design PR #3](https://github.com/hayferdahmer/Eclipse-SC/pull/3).

## 10. Status

This audit is documentation-only. It does not implement features, authorize Cleaner code, change the default branch, merge PR #3, create a release tag, or claim 1.0.0 is ready.
