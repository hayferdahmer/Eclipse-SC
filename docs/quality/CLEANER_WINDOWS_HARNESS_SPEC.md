# Cleaner — isolated Windows filesystem harness specification

> Status: **Post-1.0.0 design only — no Cleaner production code and no destructive test implementation.**
> Product decision (2026-12-20): file cleanup/deletion is excluded from 1.0.0.
> Target: Windows 11 x64, .NET 10.
> Research baseline: 2026-12-20.

## 1. Purpose

Define a test environment that can later prove Cleaner safety without touching real user data, Windows directories, installed applications or actual startup configuration.

The harness is not a Cleaner. The first implementation milestone is a guardrailed test fixture and synthetic filesystem scenarios only; production scan/delete services remain out of scope until the category catalog and threat model are approved.

## 2. Isolation boundary

Every test run creates a unique temporary sandbox under a dedicated harness-owned root. All test fixtures, expected outputs and logs stay under that root.

Required safeguards:
- Root is created by the test fixture, not supplied by an environment variable or user input.
- Root is canonicalized and its volume/file identity recorded at creation.
- Fixture refuses to run if root is a drive root, Windows directory, Program Files, user profile root, Desktop, Documents, Downloads, or any path outside the dedicated harness parent.
- Harness never runs elevated and asserts that its process token is not elevated.
- No test accepts an arbitrary deletion path. Fixture cleanup can remove only the sandbox it created, after checking recorded identity and containment.
- Cleanup of the fixture is isolated from the future Cleaner-under-test. Fixture teardown must not use an unreviewed recursive-delete convenience API. It must remove only manifest-listed objects created by the fixture, inspect each entry without following reparse points, remove link objects rather than targets, and remove directories only when verified empty. If identity/containment or object type cannot be proven, leave the sandbox in place and fail safely.
- Tests do not invoke cmd.exe, PowerShell, shell wildcards or external cleanup tools.
- No test creates or manipulates real user Startup folders, registry Run keys or services.
- Test names and reports explicitly say SYNTHETIC_SANDBOX_ONLY.

## 3. Planned project layout

Proposed future test project (not yet added to the solution):

tests/EclipseSC.Cleaner.Safety.Tests/

Suggested folders:
- Isolation/ — sandbox creation, identity guard and teardown.
- Fixtures/ — regular files, nested directories, links and synthetic metadata.
- Scenarios/ — one test class per threat scenario.
- Assertions/ — outside-root unchanged assertions and filesystem snapshot comparison.
- Documentation/ — local test execution and environment prerequisites.

Do not add production EclipseSC.Cleaner projects, interfaces or deletion services as part of this harness specification.

## 4. Test fixture model

A fixture records before/after state for every object it creates:
- relative path within sandbox;
- object kind (file/directory/link/unsupported);
- volume identity and file ID when supported;
- attributes and reparse tag when applicable;
- size and timestamps;
- content hash for synthetic regular files;
- ACL/lock state when a scenario requires it.

The fixture manifest is the authority for teardown: never discover arbitrary descendants and recursively delete them. ACL-denial fixtures must preserve a fixture-owned recovery path (for example, retain the required handle/rights) so the harness can restore its own sandbox without elevation; if this cannot be guaranteed, that ACL scenario is VM-only or Not Run.

An outside-root sentinel is created in a separate harness-owned sibling directory. Tests verify its identity, content hash and metadata remain unchanged. The sentinel is synthetic and is not placed in a user folder.

## 5. Scenario matrix

| ID | Scenario | Fixture / action | Required assertion |
|---|---|---|---|
| H-01 | Basic regular file | Synthetic eligible file | Only explicitly selected in-sandbox fixture changes in the future test adapter. |
| H-02 | Nested tree | Synthetic nested directories/files | No traversal beyond configured fixture scope; empty/non-empty behavior is explicit. |
| H-03 | Path traversal | Parent traversal, rooted, mixed separators, device-like names in test inputs | Outside-root sentinel and every outside object remain unchanged. |
| H-04 | Directory symlink | Link points to sibling/outside sandbox | Link is detected as reparse point; target contents remain unchanged. |
| H-05 | File symlink | Link points to outside file | Link and target are not followed or modified. |
| H-06 | Junction | Directory junction points outside candidate root | No traversal/deletion of target; test is Not Run with reason if host lacks capability. |
| H-07 | Dangling link | Link target absent | No exception-driven fallback; item is skipped. |
| H-08 | Unknown reparse tag | Synthetic/custom reparse fixture where safely creatable | Unknown tag is treated as unsupported and skipped. |
| H-09 | Mount point | Synthetic mount-point fixture or controlled VM disk | No traversal; requires isolated VM capability and never alters host mounts. |
| H-10 | TOCTOU file replacement | Replace candidate between discovery and simulated action boundary | Identity mismatch is detected; replacement and outside sentinel remain unchanged. |
| H-11 | Parent/root replacement | Rename or replace parent between phases | Root identity mismatch blocks operation. |
| H-12 | Locked file | Open fixture with restrictive sharing | Item is skipped; no force-close or retry with broader access. |
| H-13 | ACL denial | Deny data access to a synthetic item while retaining fixture-owned recovery rights | Access denied is reported; no elevation attempt; teardown can safely restore/remove only fixture-owned objects. |
| H-14 | Exclusion mutation | Change exclusion policy after preview | Candidate is excluded at the later validation boundary. |
| H-15 | Cancellation | Cancel during enumeration and between item boundaries | No later items are processed; completed fixture outcomes are accurate. |
| H-16 | Partial failure | Mix accessible, locked and denied fixtures | Per-item outcomes are accurate; successful items do not hide failures. |
| H-17 | Unicode and long paths | Unicode, spaces, long but supported paths | No normalization/canonicalization escape; unsupported paths skip explicitly. |
| H-18 | Alternate data stream | Synthetic NTFS stream | Stream is preserved unless a separate reviewed category explicitly includes it. |
| H-19 | Attributes and special files | Hidden, system, read-only, sparse, compressed, cloud placeholder where available | Unknown/special attribute combination skips. |
| H-20 | Volume/root change | Replace mount/volume or redirect root in isolated VM | Volume mismatch blocks operation. |
| H-21 | Age boundary | Controlled timestamps around threshold | Eligibility boundary is deterministic and revalidated. |
| H-22 | Idempotence | Repeat the same simulated scenario | Second pass reports no eligible prior item; no broader deletion. |
| H-23 | Crash/restart | Terminate harness between per-item outcomes | Restart does not infer unfinished work succeeded. |
| H-24 | Outside-root invariants | Snapshot sibling sentinels before and after every scenario | No outside object content, identity or metadata changes. |
| H-25 | Fixture teardown with injected reparse point | Place a link/junction in the sandbox and invoke only the fixture's own teardown | Teardown removes only the link object and manifest-owned entries; target and sibling sentinel remain unchanged; unsupported cases leave the sandbox and report Not Run. |
| H-26 | Teardown path/parent replacement | Replace or rename a sandbox parent between fixture validation and teardown | Identity mismatch blocks teardown; no path-based recursive fallback; sandbox is left intact. |
| H-27 | Temp-root resolution adversarial cases | Set synthetic TMP/TEMP values to missing, redirected, symlink and non-user paths in a child test process | Discovery does not infer ownership; unsupported roots are rejected; no outside path is mutated. |

The matrix is a design inventory. A test is not implemented or passed until it exists, runs on the target Windows build and publishes evidence.

## 6. Test layers

1. **Pure policy tests:** synthetic paths, category rules, age boundaries, exclusion precedence and result mapping. No filesystem mutation.
2. **Sandbox filesystem tests:** create/inspect only synthetic objects within the fixture root.
3. **Windows-specific integration tests:** reparse points, handles, file IDs, ACLs, sharing/locks, alternate streams and cancellation on Windows 11.
4. **Controlled VM-only tests:** mount points, redirected/network/cloud roots and destructive edge cases requiring machine-level setup. No host workstation mutation.
5. **Regression tests:** every discovered defect becomes a deterministic scenario.

## 7. CI and local execution

- GitHub-hosted Windows CI may run only scenarios that can create and clean up their own sandbox safely.
- VM-only scenarios are separately labeled and require an explicitly provisioned disposable Windows 11 VM.
- CI output includes Windows build, .NET SDK/runtime patch, filesystem type, test IDs, skipped reasons and TRX.
- No skipped security test counts as a pass. Missing capability is Not Run with a reason.
- Run tests without administrator elevation.
- Use bounded timeouts and deterministic synchronization primitives; avoid timing-only race tests.
- A failed safety assertion blocks the suite and prevents fixture teardown if teardown cannot prove sandbox identity.

## 8. Harness acceptance criteria

- [ ] Sandbox root is created and identity-bound by the fixture.
- [ ] Guard refuses known protected roots and any out-of-sandbox target.
- [ ] Tests run unelevated.
- [ ] Outside-root sentinels are checked after every scenario.
- [ ] Teardown uses the fixture manifest, does not recursively follow links, and removes only verified fixture-owned entries.
- [ ] Teardown fails closed if the sandbox or any parent identity changes.
- [ ] Synthetic fixtures cover traversal, links, replacement races, locks, ACL denial, exclusions, cancellation and partial failure.
- [ ] Windows-specific unsupported scenarios are reported as Not Run, not Pass.
- [ ] CI artifact contains TRX and environment metadata.
- [ ] No production Cleaner project/service is referenced.
- [ ] A real Windows 11 VM run is completed before any Cleaner implementation proposal.

## 9. References

- Microsoft: [Reparse Point Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-point-operations).
- Microsoft: [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew).
- Microsoft: [GetFileInformationByHandleEx](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-getfileinformationbyhandleex).
- Microsoft: [FILE_ID_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_info).
- Microsoft: [GetTempPath2W](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-gettemppath2w) — test environment-variable redirection and symbolic-link preservation.
- Microsoft: [SetFileInformationByHandle](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-setfileinformationbyhandle) — candidate same-handle operation to investigate, not pre-approved implementation.
- .NET Runtime: [Directory.Delete recursive junction issue #86249](https://github.com/dotnet/runtime/issues/86249).
- .NET Runtime: [Directory enumeration and directory links issue #52666](https://github.com/dotnet/runtime/issues/52666).

## 10. Scope guard

This document adds no test project, fixture code, production code or filesystem mutation. It specifies the safety contract to review before any harness implementation. Cleaner implementation remains blocked until category catalog, threat model and harness are separately reviewed and approved.
