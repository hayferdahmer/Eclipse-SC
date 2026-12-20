# Cleaner design review — first technical pass

> Review date: 2026-12-20  
> Reviewed branch: `feat/cleaner-safety-specification`  
> PR: [#3](https://github.com/hayferdahmer/Eclipse-SC/pull/3)  
> Result: **Technical changes incorporated; design and implementation approvals remain open.**
> Product decision: **CAND-01 Deferred; no Cleaner deletion feature in 1.0.0.**  
> Scope: documentation and API-contract review only. No Cleaner implementation or test harness code.

## 1. Executive result

The three design documents establish the correct high-level posture: least privilege, read-only discovery, explicit exclusions, fail-closed behavior, no traversal through reparse points, synthetic test data and no privileged fallback.

However, three safety claims need stronger engineering definitions before any test code is written:

1. **Temp root is not trusted by API resolution alone.** Windows `GetTempPath2` uses environment-variable precedence for non-SYSTEM processes, preserves symbolic links and does not verify that the path exists or is accessible. .NET `Path.GetTempPath` invokes that API where available and falls back to `GetTempPath`. The returned path is discovery input, not proof of user ownership or safe locality.
2. **“Not in use” cannot be proven by a simple lock/share probe.** Windows sharing modes constrain compatible opens, and a conflicting open can yield a sharing violation. But a successful open does not prove that an application has no logical dependency or will not reopen the file. The product must avoid presenting this as a guarantee.
3. **Path revalidation does not close TOCTOU.** Reopen + compare File ID + close + delete by path still permits a replacement between check and mutation. The exact validated object must remain bound through the mutation. A same-handle disposition operation is a candidate for investigation, not an approved implementation; exact filesystem/runtime behavior must be tested.

The harness specification also needs to treat its own teardown as security-sensitive. A fixture must not recursively delete an arbitrary tree or follow a reparse point while cleaning up after a test.

## 2. Findings

### F-01 — Temp-path resolution is not an ownership guarantee

**Severity:** High  
**Affected:** CAND-01, TM-08, H-27

Microsoft documents that `GetTempPath2` selects `TMP`, `TEMP`, `USERPROFILE`, or the Windows directory for non-SYSTEM processes. It does not check existence or access rights and preserves symbolic links. .NET uses this API where exposed.

**Required decision:**
- Define the exact accepted root (including whether environment-variable redirection is allowed).
- Verify current-user ownership/ACL policy, local volume and all path-component reparse behavior.
- Reject missing, inaccessible, redirected, network, removable, cloud-backed, shared, or otherwise ambiguous roots.
- Do not silently substitute a guessed default path.

**Current disposition:** CAND-01 Deferred and excluded from 1.0.0.

Sources: [GetTempPath2W](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-gettemppath2w), [.NET Path.GetTempPath](https://learn.microsoft.com/en-us/dotnet/api/system.io.path.gettemppath).

### F-02 — Age threshold is not a disposal guarantee

**Severity:** High  
**Affected:** CAND-01

Microsoft's Disk Cleanup documentation describes its own Temporary Files category and a one-week criterion. That is useful evidence about Windows Disk Cleanup, not a universal contract for every file placed in a process temp directory. A third-party process may use temp data beyond that interval or reopen it later.

**Required decision:**
- Keep seven days as a research comparison only, not a product safety guarantee.
- Define ownership/retention evidence independently.
- If the category cannot be justified without assuming age means disposable, defer it.

Source: [cleanmgr — Temporary Files](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/cleanmgr).

### F-03 — “Not in use” is not a binary filesystem fact

**Severity:** High  
**Affected:** CAND-01, TM-05, H-12

Windows share modes determine whether compatible subsequent opens can be made. A sharing violation is useful evidence to skip an item. Absence of a sharing violation does not prove that an application has no semantic dependency or will not reopen the file.

**Required decision:**
- Treat sharing violations and access conflicts as Skip.
- Do not describe a successful probe as proof that a file is unused.
- Define the residual risk and the conservative category ownership/retention policy.
- If the residual risk is not acceptable, reject/defer CAND-01.

Sources: [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew), [Closing and Deleting Files](https://learn.microsoft.com/en-us/windows/win32/fileio/closing-and-deleting-files).

### F-04 — Same-object mutation must be specified

**Severity:** Critical  
**Affected:** TM-03, TM-04, catalog path/identity requirements, future execution contract

A scan-time path is not identity. Comparing volume serial + File ID from two handles helps identify the same open file at those moments, but a separate later path-based delete is still a new name lookup and leaves a race window.

**Required decision:**
- Specify the complete handle lifecycle from candidate open through final disposition.
- Open reparse points themselves when inspecting link entries; do not resolve their targets.
- Validate parent/root identity and candidate identity.
- Investigate `SetFileInformationByHandle` with file disposition on the same validated handle, and prove behavior on each supported filesystem.
- If same-handle mutation cannot be established for an item/filesystem, skip it. Do not fall back to path-based delete.

Sources: [FILE_ID_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_info), [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew), [SetFileInformationByHandle](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-setfileinformationbyhandle).

### F-05 — Harness teardown is part of the attack surface

**Severity:** High  
**Affected:** H-04–H-11, H-24 and isolation boundary

The harness deliberately creates links and may simulate parent replacement. Its own cleanup must not use an unreviewed recursive delete, because that would reintroduce the class of bug the harness exists to detect.

**Required decision:**
- Use a fixture-owned manifest of created entries.
- Inspect each entry without following reparse points.
- Remove link objects themselves; remove directories only after proving they are empty.
- Retain fixture-owned recovery rights for ACL tests; never elevate to clean up.
- If identity or containment cannot be proven, leave the sandbox and report failure/Not Run.
- Add teardown-specific reparse and parent-replacement tests.

### F-06 — Windows-hosted CI is not the final safety environment

**Severity:** Medium  
**Affected:** Harness CI and acceptance criteria

Hosted Windows CI is appropriate for build and sandbox scenarios, but does not prove behavior across every Windows 11 build, filesystem, provider or local policy. Mount points, network redirection and cloud-provider scenarios need a disposable VM and explicit Not Run reporting when unavailable.

**Required decision:** Keep hosted CI as an automated gate; require an isolated Windows 11 VM verification report before any implementation proposal.

## 3. Category disposition after review

| Category | Disposition | Reason |
|---|---|---|
| CAND-01 — current user's temp directory | **Deferred; excluded from 1.0.0** | Root discovery, ownership/ACL, redirection, logical-use risk and same-handle mutation are unresolved. |
| CAND-02 — Eclipse SC-owned transient workspace | **Deferred / future-only** | No such data exists yet; do not create a cache solely to enable cleanup. |
| CAND-03 — third-party application temp data | **Rejected for 1.0.0** | No reliable universal ownership/retention contract. |

No category is approved for deletion.

## 4. Harness additions required

The harness specification now tracks:
- H-25: teardown with injected reparse point.
- H-26: teardown after sandbox parent replacement.
- H-27: adversarial TMP/TEMP resolution in a child process.
- ACL fixture recovery rights and manifest-based teardown.

These are specification additions only. They are not implemented or passed.

## 5. Approval gates remaining

- [x] User confirms CAND-01 remains Deferred and all file cleanup/deletion is excluded from 1.0.0.
- [ ] User reviews and accepts the threat model, including the stated limits of file-use detection and TOCTOU mitigation.
- [ ] User reviews and accepts the harness specification, especially fixture teardown.
- [ ] Exact temp-root policy is decided before any category approval.
- [ ] Same-handle mutation design is prototyped only inside the approved isolated harness and independently reviewed.
- [ ] Disposable Windows 11 VM evidence is published.
- [ ] Only after these gates: a separate harness implementation proposal; still no Cleaner production code until separately authorized.

## 6. Scope confirmation

This review adds documentation only. It does not add a test project, fixture code, Cleaner service, delete API, broker, SQLite provider, package or filesystem mutation. PR #3 remains Draft and must not be merged as product approval.
