# Junk Cleaner — cleanup category catalog

> Status: **Draft for post-1.0.0 research — no category is approved for deletion.**
> Product decision (2026-12-20): **no file-cleanup/deletion functionality in 1.0.0; CAND-01 is Deferred.**
> Target if separately reconsidered: Windows 11 x64, .NET 10.
> Research baseline: 2026-12-20.

This document defines candidate targets and exclusions for a possible future Cleaner. It is a product/security boundary, not permission to implement deletion. Every candidate remains disabled until its exact Windows behavior, ownership, test evidence and UX are reviewed. This catalog is not part of the 1.0.0 feature commitment.

## 1. Decision rules

A candidate may move to **Approved** only when:
1. Its source is an official Windows known folder/API or a narrowly defined Eclipse SC-owned location.
2. The location is discovered at runtime; no assumption that a known folder always has its default path.
3. Data ownership and application lifecycle are understood.
4. The operation is restricted to a per-user, non-system allowlist without elevation.
5. The category has explicit age/eligibility, exclusion and in-use rules.
6. Read-only scan, preview, identity revalidation and failure reporting are demonstrated in the isolated Windows harness.
7. Threat risks are mitigated and residual risks accepted.
8. User-facing copy explains exactly what is eligible and what will not be touched.

If any requirement is unclear, the category remains Deferred or Rejected. A folder named “Temp” is not proof that every descendant is disposable.

## 2. Candidate categories

| ID | Candidate | Proposed scope | Current status | Main concern |
|---|---|---|---|---|
| CAND-01 | Current user's temporary directory | No deletion scope defined; not in 1.0.0. Investigation only if separately authorized after 1.0.0. | **Deferred — excluded from 1.0.0** | `TMP`/`TEMP` redirection, symbolic links, ACL/ownership ambiguity, concurrent use and TOCTOU. |
| CAND-02 | Eclipse SC-owned transient workspace | Only files created by Eclipse SC in a dedicated, versioned, app-owned cache/temp subdirectory with a documented manifest and lifecycle. | Candidate; not approved; not in 1.0.0 | Ownership must be provable; no shared parent or guessed filename patterns. |
| CAND-03 | Third-party application temporary data | No third-party app locations in 1.0.0. | Rejected for 1.0.0 | No universal ownership/liveness contract; broad app-data cleanup risks settings, state, sessions and caches. |

### CAND-01 — current user's temporary directory

**Disposition:** Deferred and excluded from 1.0.0. This is not authorization for a future implementation.

**Discovery — unresolved:** `Path.GetTempPath()` on Windows uses `GetTempPath2` where available, otherwise `GetTempPath`. The Win32 resolution can select `TMP`, `TEMP`, `USERPROFILE`, or the Windows directory; it preserves symbolic links and does not verify existence or access rights. Therefore the returned string is only a discovery hint, not proof of a private, per-user, local Temp root. The implementation decision must specify exact API/runtime behavior, root policy, ACL/owner checks, volume type and reparse-point checks. If any condition is ambiguous, reject the root. Do not create a default path assumption or silently substitute another directory. Record root and volume identity only after validation.

**No deletion eligibility is proposed for 1.0.0.** The seven-day threshold in Microsoft's Disk Cleanup description is specific to the Windows Disk Cleanup Temporary Files category; it is not a general guarantee that arbitrary files in a process-resolved temp path are disposable. It may be retained as a research comparison, but must not become an Eclipse SC deletion rule without independent ownership/retention evidence.

A lock/share-mode probe can identify some conflicting open handles, but absence of a sharing violation does not prove that an application has no logical dependency on a file or will not reopen it. The category needs a conservative, tested operational policy and explicit residual-risk acceptance; if this cannot be established, CAND-01 remains Deferred.

**Mandatory skips for any future prototype:** directories and nested trees; recent files; access-denied or sharing-violation files; changed identity; path/root/volume mismatch; every reparse point; cloud/offline placeholders; unsupported attributes/streams; and all files with ambiguous ownership. Do not label a file “not in use” merely because an open attempt succeeded.

**Open questions before any future approval:** exact root-resolution API and runtime support; accepted canonical root and ACL/owner policy; whether environment-variable redirection is always rejected; how to treat symbolic links in any path component; how to classify file systems/volumes; liveness semantics and limits; how to keep the validated object bound through the mutation; age/clock semantics; and files created by elevated processes or other users.

### CAND-02 — Eclipse SC-owned transient workspace

This category is not useful until Eclipse SC itself creates transient data. If introduced, it must have:
- A dedicated app-owned root under the current user's local application data location, resolved via Known Folder APIs.
- A manifest/schema version and explicit item ownership.
- No overlap with settings, database, reports, logs, user exports or recovery data.
- A retention contract documented with the feature that creates the data.
- Tests proving unknown files and files from newer schema versions are preserved.

Do not create a cache directory or storage dependency solely to make this category possible.

## 3. Explicit exclusions for 1.0.0

All file cleanup and deletion functionality is excluded from 1.0.0, including every candidate above. Additional exclusions:
