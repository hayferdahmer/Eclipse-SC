# Junk Cleaner — threat model

> Status: **Draft for review — implementation blocked.**
> Scope: potential post-1.0.0 non-elevated, per-user Cleaner; all cleanup/deletion is excluded from Eclipse SC 1.0.0.
> Target: Windows 11 x64, .NET 10.
> Research baseline: 2026-12-20.

## 1. Security objective

The Cleaner must never delete or modify data outside an explicitly approved category and must fail closed when it cannot prove that a candidate is still the same eligible filesystem object discovered during the read-only scan.

**Primary property:** uncertainty, race, unsupported filesystem behavior, access failure or identity mismatch results in Skip + report, never broader access or a destructive retry.

This model covers the proposed Cleaner only. It does not authorize implementation.

## 2. Assets to protect

- User-created files and application data.
- Windows operating-system, update, servicing and recovery data.
- Other users' profiles and shared machine data.
- Authentication material, browser sessions and credentials.
- File metadata, ACLs, alternate streams and reparse-point targets.
- User exclusions, scan preview and cleanup history.
- Integrity of Eclipse SC and any future broker boundary.
- Availability and recoverability of the host filesystem.

## 3. Trust boundaries and assumptions

| Boundary | Trust assumption | Required control |
|---|---|---|
| User-selected category/root → scanner | User intent is not proof of safe ownership | Reviewed category allowlist; validate category identity and root. |
| Filesystem namespace → path strings | Paths can be redirected, replaced or resolve differently | Handle-based inspection, volume/root checks, identity revalidation. |
| Directory entry → target object | Reparse points may redirect normal traversal | Detect FILE_ATTRIBUTE_REPARSE_POINT; do not follow; reject unknown tags. |
| Scan time → execution time | Concurrent process can replace, move or modify entries after any path-based check | Keep the exact validated object bound through mutation; path re-open + compare + later path delete is insufficient. Prefer a supported same-handle operation; otherwise skip. |
| Desktop process → OS | Desktop is unprivileged | No elevation for ordinary cleanup; no silent privileged fallback. |
| Desktop → future broker | IPC input is untrusted | Broker out of scope unless required; typed allowlist, strict ACL/identity/protocol if separately approved. |
| External data → logs/reports | Paths and errors may contain private information | Local-only reports, bounded retention, path redaction on export. |

Assumptions to validate on the supported Windows build:
- Filesystem providers and filters can affect observed behavior.
- A path may be redirected, mounted, cloud-backed or backed by a network provider.
- File locks and access checks can change during a scan.
- A successful path lookup does not prove the same object will exist at execution time.
- A hosted Windows runner is not proof of safety on the supported Windows 11 client.

## 4. Adversaries and failure sources

This is primarily a safety model, not a malware-removal feature. It considers:
- A normal concurrent application creating, deleting, renaming or locking files while scanning.
- A local process able to modify entries inside a candidate directory.
- A malicious or malformed directory tree containing traversal names, links or reparse points.
- A user changing exclusions or selecting a different category between preview and execution.
- Filesystem/provider errors, access denial, disk disconnection, cancellation and partial I/O.
- A compromised or incorrectly elevated process, if a privileged component is ever introduced.

The design does not claim to defend against a fully compromised Windows kernel, malicious administrator, storage firmware compromise or arbitrary code execution inside Eclipse SC. Such cases are outside the potential future Cleaner threat boundary and must not justify weakening ordinary safety controls.

## 5. Threat scenarios and mitigations

| ID | Scenario | Impact | Required mitigation / test |
|---|---|---|---|
| TM-01 | Traversal, rooted/device path or separator confusion escapes approved root | Deletion outside category | Reject unexpected path forms; validate containment by handles and volume; adversarial fixtures. |
| TM-02 | Junction, symlink, mount point or unknown reparse tag redirects traversal | System/user data deletion | Reparse point is terminal skip; inspect without following; tests for file/dir links, dangling links, mount points and unknown tags. |
| TM-03 | Candidate replaced after scan, or replaced after revalidation but before a path-based delete | TOCTOU deletion of a different object | Capture identity; open without following reparse points; verify identity and policy on the handle; perform any mutation against that same handle where supported. A path-based delete after closing the verification handle is not an acceptable proof. Test replacement at both boundaries. |
| TM-04 | Parent directory replaced or redirected after scan | Root escape | Revalidate relevant parent/root identity; test parent swap and root rename/replacement. |
| TM-05 | File has a conflicting open handle, is concurrently written, or is logically required by an application despite no conflicting handle | Data loss/application failure | Never force-close or weaken sharing. Treat sharing violations as Skip. A successful open is not proof of semantic non-use; require a conservative ownership/retention policy and document residual risk. |
| TM-06 | Access denied or ACL changes during operation | Partial/incorrect cleanup | No privilege escalation; per-item failure; test deny ACL and ACL mutation. |
| TM-07 | Exclusion added/changed after preview | User preference bypass | Bind preview to exclusion-policy version; re-evaluate exclusions before action. |
| TM-08 | Temp root is redirected to network/removable/cloud-backed location | Cross-boundary/provider side effects | Default reject unsupported volume/provider classes; test redirection and unavailable roots. |
| TM-09 | Special object, alternate data stream or unexpected attributes appear | Data/metadata loss | Explicit supported object/attribute matrix; unknown objects skip; ADS and special-attribute tests. |
| TM-10 | Cancellation or process crash during a batch | Incomplete cleanup and misleading report | Cancellation checkpoints; per-item outcomes; idempotent restart behavior; crash/partial batch tests. |
| TM-11 | Size/age changes between scan and execution | Incorrect preview or unsafe eligibility | Recalculate age/size/eligibility at execution; test mutation. |
| TM-12 | Log or report leaks full user paths | Privacy exposure | Local-only bounded history; redact exported paths; test export. |
| TM-13 | Future broker accepts arbitrary paths/commands | Privilege escalation | Broker not in 1.0.0 by default; if later justified, typed allowlist, caller identity, restrictive pipe ACL, protocol/version/size/time limits and no shell. |
| TM-14 | Runtime API behavior differs across patch/build | Unsafe traversal/deletion | Pin tested runtime matrix; source/issue review; regression tests on exact runtime; prefer handle-based operations where needed. |

## 6. Mandatory security invariants

1. **Least privilege:** Desktop runs unelevated. No automatic UAC retry.
2. **Allowlist only:** candidate belongs to a reviewed category and root.
3. **Read-only discovery:** scan performs no filesystem mutation.
4. **No link traversal:** all reparse points are skipped unless separately reviewed.
5. **No path-only authorization:** strings are labels/addresses, not proof of identity.
6. **Same-object mutation:** object identity, root/volume, attributes, age, exclusion and category policy are checked on an opened handle. The operation must remain bound to that handle; a later path-based delete is not authorized by an earlier check.
7. **No recursive blind deletion:** never pass an unverified directory to a recursive delete convenience API.
8. **Fail closed:** unsupported/error/ambiguous means skip.
9. **No destructive fallback:** no cmd, PowerShell, wildcard command, external utility or privileged retry.
10. **Auditable result:** each candidate has a precise outcome such as Eligible, Excluded, SkippedChanged, SkippedReparsePoint, SkippedInUse, AccessDenied, Failed or Cancelled.
11. **User control:** preview and explicit confirmation before any future destructive action; no background automatic deletion in 1.0.0.
12. **No silent data collection:** paths/content are not sent to cloud/telemetry.

## 7. Security review gates

The Cleaner remains blocked until all gates pass:

- [ ] Category catalog reviewed and exact category set approved.
- [ ] Every category has official source references and documented root resolution.
- [ ] Threat scenarios TM-01–TM-14 mapped to concrete tests or explicitly out-of-scope rationale.
- [ ] Isolated Windows harness and safety guardrails reviewed.
- [ ] Windows 11 test results include build, runtime patch and filesystem type.
- [ ] No destructive test can target a real user/system directory.
- [ ] Preview/exclusion/identity semantics specified, including same-handle mutation and the limits of “in-use” detection.
- [ ] Residual risks documented and accepted.
- [ ] User explicitly approves category catalog, threat model and test harness.
- [ ] Separate implementation proposal and scope review completed.

## 8. References

- Microsoft: [Known Folders](https://learn.microsoft.com/en-us/windows/win32/shell/known-folders).
- Microsoft: [Configure Storage Sense](https://learn.microsoft.com/en-us/windows/configuration/storage/storage-sense).
- Microsoft: [Reparse Point Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-point-operations).
- Microsoft: [Reparse Points and File Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-points-and-file-operations).
- Microsoft: [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew).
- Microsoft: [GetFileInformationByHandleEx](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-getfileinformationbyhandleex).
- Microsoft: [FILE_ID_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_info).
- Microsoft: [GetTempPath2W](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-gettemppath2w).
- Microsoft: [SetFileInformationByHandle](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-setfileinformationbyhandle).
- Microsoft: [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew).
- .NET Runtime: [Issue #86249](https://github.com/dotnet/runtime/issues/86249), [Issue #52666](https://github.com/dotnet/runtime/issues/52666).

## 9. Status

This threat model is a review artifact. No Cleaner implementation, deletion API, broker or production filesystem operation is introduced by this document.
