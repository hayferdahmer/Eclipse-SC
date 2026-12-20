# Junk Cleaner — cleanup category catalog

> Status: **Draft for review — no category is approved for deletion yet.**
> Target: Eclipse SC 1.0.0, Windows 11 x64, .NET 10.
> Research baseline: 2026-12-20.

This document defines candidate targets and exclusions for a future Cleaner. It is a product/security boundary, not permission to implement deletion. Every candidate remains disabled until its exact Windows behavior, ownership, test evidence and UX are reviewed.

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
| CAND-01 | Current user's temporary directory | Individual regular files under the current user's resolved temporary directory; nested folders require separate approval. | Candidate; not approved | Applications may still own or use files; path can be redirected or replaced. |
| CAND-02 | Eclipse SC-owned transient workspace | Only files created by Eclipse SC in a dedicated, versioned, app-owned cache/temp subdirectory with a documented manifest and lifecycle. | Candidate; not approved | Ownership must be provable; no shared parent or guessed filename patterns. |
| CAND-03 | Third-party application temporary data | No third-party app locations in 1.0.0. | Rejected for 1.0.0 | No universal ownership/liveness contract; broad app-data cleanup risks settings, state, sessions and caches. |

### CAND-01 — current user's temporary directory

**Discovery:** resolve the current process/user temporary directory at runtime using the documented .NET/Windows mechanism selected by a later API decision. Do not construct a default path or assume a drive letter. Record the resolved root and volume identity for the scan session.

**Proposed eligibility for investigation (not an approved deletion rule):**
- Candidate is a regular file directly under the resolved root. Nested directories are excluded until separately reviewed.
- Last-write age is at least seven full days at scan time. This is only an initial conservative threshold for testing, not proof of disposability. Microsoft Disk Cleanup documentation describes temporary files not modified within the last week as safe candidates; that statement does not guarantee arbitrary application temp files are unused.
- Item is not open/in-use under the final, tested liveness policy.
- Item and path components remain within the verified root and expected volume.
- Item is not a reparse point, cloud placeholder, device, alternate stream, or unsupported special object.
- No configured exclusion matches the item.

**Mandatory skips:** directories; recent files; locked or inaccessible files; changed identity; path/root/volume mismatch; reparse points of every tag; files with ambiguous ownership; and anything whose safety cannot be established.

**Open questions before approval:** precise API and semantics for resolving the temp directory; reliable liveness handling; handling of files created by elevated processes or other users; whether redirected/network temp roots are rejected; age calculation and clock changes.

### CAND-02 — Eclipse SC-owned transient workspace

This category is not useful until Eclipse SC itself creates transient data. If introduced, it must have:
- A dedicated app-owned root under the current user's local application data location, resolved via Known Folder APIs.
- A manifest/schema version and explicit item ownership.
- No overlap with settings, database, reports, logs, user exports or recovery data.
- A retention contract documented with the feature that creates the data.
- Tests proving unknown files and files from newer schema versions are preserved.

Do not create a cache directory or storage dependency solely to make this category possible.

## 3. Explicit exclusions for 1.0.0

| Excluded area | Decision | Reason |
|---|---|---|
| Downloads, Desktop, Documents, Pictures, Videos, Music | Excluded | User-authored/retained content; Storage Sense's separate configurable policy is not permission for Eclipse SC to delete it. |
| Recycle Bin | Excluded | Permanent deletion and restore semantics belong to Windows/user workflow. |
| Browser caches, cookies, passwords, sessions, profiles | Excluded | Authentication/session state and privacy-sensitive app-owned data. |
| Game launchers, game caches, saves, mods and shader caches | Excluded | May contain user state, downloads or rebuild state; no per-app ownership contract in 1.0.0. |
| Windows Update/Delivery Optimization caches and servicing data | Excluded | OS-managed maintenance and update reliability. |
| WinSxS, Windows Installer cache, DriverStore, Prefetch, System Volume Information, restore points | Excluded | System-managed or recovery-critical content. |
| Crash dumps, diagnostic logs, ETW traces | Excluded by default | May be required for diagnosis; no retention/consent model in 1.0.0. |
| AppData\Roaming and arbitrary LocalAppData subtrees | Excluded | Contains settings, databases, sessions and application-owned state. |
| Shared/public temp locations and other users' profiles | Excluded | Cross-user boundary and elevated access risk. |
| Network shares, redirected roots, removable media, cloud placeholders | Excluded pending separate review | Different identity, availability, reparse and provider semantics. |
| Any system-wide or elevated cleanup | Excluded | 1.0.0 desktop remains unelevated; no general-purpose privileged cleaner. |

## 4. Path and identity requirements

- Known Folder paths must be obtained through the platform's supported Known Folder mechanism; default path strings are not authoritative because Known Folders can be redirected, including to network locations.
- A path string is not an object identity. Future implementation must define handle-based identity checks and root/volume containment.
- Reparse points must be detected and treated as terminal skip objects. Do not traverse or recursively delete through them.
- Scan is read-only. Preview is advisory and does not authorize later deletion by itself.
- Immediately before any future mutation, revalidate root, volume, file identity, attributes, exclusions, age and eligibility. Any mismatch means skip.
- Unknown attributes, tags, errors or filesystem behavior mean skip and report.
- No command shell, wildcard deletion or external cleaner process.

## 5. Storage Sense relationship

Windows Storage Sense has independent settings for user temporary files, Downloads, Recycle Bin, cloud-backed content and execution cadence. Eclipse SC must not change Storage Sense settings, override policy, or imply its own candidate rules are equivalent to Windows policy. In 1.0.0, Storage Sense remains owned by Windows.

## 6. Required evidence per category

Before approval, attach official API/Windows references and date checked; root-resolution/redirection policy; ownership/liveness analysis; exact positive and negative rules; threat mapping; harness test IDs/results on Windows 11; UX wording; and an explicit Approved, Deferred or Rejected decision.

## 7. References

- Microsoft: [Known Folders](https://learn.microsoft.com/en-us/windows/win32/shell/known-folders).
- Microsoft: [Working with Known Folders in Applications](https://learn.microsoft.com/en-us/windows/win32/shell/working-with-known-folders).
- Microsoft: [KNOWNFOLDERID](https://learn.microsoft.com/en-us/windows/win32/shell/knownfolderid).
- Microsoft: [Configure Storage Sense](https://learn.microsoft.com/en-us/windows/configuration/storage/storage-sense).
- Microsoft: [cleanmgr](https://learn.microsoft.com/en-gb/windows-server/administration/windows-commands/cleanmgr) — Disk Cleanup's description of temporary files; candidate lead, not a universal safety guarantee.
- Microsoft: [Reparse Point Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-point-operations).
- Microsoft: [GetFileInformationByHandleEx](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-getfileinformationbyhandleex).
- Microsoft: [FILE_ID_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_info).
- .NET Runtime: [Issue #86249](https://github.com/dotnet/runtime/issues/86249) and [Issue #52666](https://github.com/dotnet/runtime/issues/52666).

A link in this document is supporting research, not a claim that the category or implementation has been approved.
