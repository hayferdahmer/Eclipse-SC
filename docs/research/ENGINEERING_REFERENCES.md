# Engineering reference library

> Reviewed: 2026-12-20  
> Scope: Eclipse SC 1.0.0 — Windows 11 x64, C# / .NET 10 LTS, WPF + MVVM, local-first desktop utility.  
> Status: curated starting library. A reference is not an implementation specification until its relevant details have been reviewed for the exact target OS/runtime and covered by tests.

This maintained bibliography prevents invented Windows behavior, undocumented assumptions, unsafe cleanup logic, and decisions based only on copied internet examples.

## 1. Source hierarchy

1. **Normative platform sources:** Microsoft Learn, Windows SDK/API documentation, .NET documentation, published support policy and security advisories. These define supported behavior and compatibility constraints.
2. **Maintained implementation sources:** official .NET runtime, WPF, Windows SDK and tool repositories. Inspect the exact release/tag and issue history. Source code and issues explain behavior but do not override documented API contracts.
3. **Books and professional references:** useful for concepts, architecture and Windows internals. Check edition and OS coverage; older books are not proof of current Windows 11 behavior.
4. **Engineering articles and conference material:** useful for alternatives and failure modes. Verify claims against primary sources and reproducible tests.
5. **Forums and community discussions:** Stack Overflow, GitHub Issues/Discussions, Microsoft Q&A and Reddit can reveal edge cases. Treat answers as hypotheses, not authority.

A forum answer, AI-generated explanation, benchmark screenshot or marketing claim is never sufficient evidence by itself.

## 2. Core platform and framework

| Area | Reference | How Eclipse SC uses it |
|---|---|---|
| .NET lifecycle | [Official .NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy) | Verify target framework, supported SDK/runtime patch and end-of-support date before releases. At review time .NET 10 is LTS with support scheduled through 2028-11-14; re-check the live policy on every release. |
| .NET releases | [Releases and support](https://learn.microsoft.com/en-us/dotnet/core/releases-and-support) | Patch cadence, SDK feature bands, runtime servicing and support rules. |
| WPF app lifecycle | [WPF application development](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/app-development/) | Startup/shutdown, resources, dialogs, exception boundaries and deployment considerations. |
| WPF + MVVM | [Windows data binding and MVVM](https://learn.microsoft.com/en-us/windows/apps/develop/data-binding/data-binding-and-mvvm) | Separate View, ViewModel and application behavior; keep business rules testable without launching the UI. |
| WPF source | [dotnet/wpf](https://github.com/dotnet/wpf) | Check supported framework behavior, release notes and known issues when a WPF-specific defect is suspected. |
| .NET runtime source | [dotnet/runtime](https://github.com/dotnet/runtime) | Investigate System.IO, diagnostics and runtime behavior against the exact shipped version. |

**Project rule:** .NET 10 is the approved baseline for the 1.0.0 plan, not a forever-fixed version. Re-evaluate the LTS choice at release planning and keep SDK/runtime patched. Do not silently retarget to a newer major version.

## 3. Windows file-system safety — critical for Junk Cleaner

| Reference | Why it matters |
|---|---|
| [Known Folders](https://learn.microsoft.com/en-us/windows/win32/shell/known-folders) | Known Folder IDs replace legacy CSIDL usage for new code; Known Folders may be redirected, including to network locations. Resolve actual locations at runtime and explicitly reject unsupported roots. |
| [Working with Known Folders in Applications](https://learn.microsoft.com/en-us/windows/win32/shell/working-with-known-folders) | Explains Known Folder APIs and redirection. |
| [KNOWNFOLDERID](https://learn.microsoft.com/en-us/windows/win32/shell/knownfolderid) | Reference for individual Known Folder identifiers and their documented defaults. A default is not proof of the actual user path. |
| [Configure Storage Sense](https://learn.microsoft.com/en-us/windows/configuration/storage/storage-sense) | Windows has separate configurable policies for user temp files, Downloads, Recycle Bin and cloud-backed content. Eclipse SC must not claim equivalence or override Windows policy. |
| [cleanmgr](https://learn.microsoft.com/en-gb/windows-server/administration/windows-commands/cleanmgr) | Disk Cleanup describes a one-week age criterion for its Temporary Files category. Treat as a research lead only, not a universal safety guarantee for arbitrary application temp data. |
| [Reparse Points](https://learn.microsoft.com/en-us/windows/desktop/FileIO/reparse-points) | Reparse points can change normal file-open behavior and may be implemented by filesystem filters. They are not ordinary directories. |
| [Reparse Points and File Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-points-and-file-operations) | Explains how file operations interact with reparse points and why traversal must account for them. |
| [Reparse Point Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-point-operations) | Documents FILE_ATTRIBUTE_REPARSE_POINT, CreateFile and FILE_FLAG_OPEN_REPARSE_POINT. |
| [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew) | Primary Win32 contract for opening file and directory handles and controlling reparse-point handling. |
| [GetFileInformationByHandleEx](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-getfileinformationbyhandleex) | Retrieves file metadata through a handle; exact information class and OS/filesystem support must be validated. |
| [FILE_ID_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_info) | Combines volume serial number and 128-bit file ID to compare identities of open handles on a computer. This is not a substitute for keeping the validated handle bound through a later mutation. |
| [GetTempPath2W](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-gettemppath2w) | Temp-path discovery follows TMP/TEMP/USERPROFILE/Windows fallback for non-SYSTEM processes, preserves symbolic links, and does not validate existence or access. Treat the result as untrusted input. |
| [.NET Path.GetTempPath](https://learn.microsoft.com/en-us/dotnet/api/system.io.path.gettemppath) | On Windows, invokes GetTempPath2 where available, otherwise GetTempPath. Runtime/OS matrix matters. |
| [SetFileInformationByHandle](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-setfileinformationbyhandle) | Documents handle-based file disposition. Evaluate as a candidate for same-object mutation; verify flags, access, reparse behavior and filesystem support before use. |
| [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew) | Documents share modes and FILE_FLAG_OPEN_REPARSE_POINT; sharing behavior is not a universal “application is not using this file” detector. |
| [Symbolic-link programming considerations](https://learn.microsoft.com/en-us/windows/win32/fileio/symbolic-link-programming-considerations) | Documents symbolic-link edge cases, including dangling links and reparse-point behavior. |
| [.NET Directory.Delete junction issue #86249](https://github.com/dotnet/runtime/issues/86249) | A confirmed Windows junction bug in recursive deletion. The issue was closed with a fix targeted at .NET 11; do not assume that fix is present in .NET 10. Verify the exact runtime patch and keep a regression test. |
| [.NET recursive enumeration and directory links issue #52666](https://github.com/dotnet/runtime/issues/52666) | Discussion of link traversal, cycles and enumeration safety. |
| [Stack Overflow: symbolic links and junctions in a directory tree](https://stackoverflow.com/questions/20594498/how-to-handle-symbolic-links-and-junction-while-deleting-or-coping-a-folder-tree) | Practical edge-case discussion. Use as a test-case lead; validate with Win32 documentation. |
| [Stack Overflow: identifying symbolic links in .NET](https://stackoverflow.com/questions/1485155/check-if-a-file-is-real-or-a-symbolic-link) | Discussion of FileAttributes.ReparsePoint and FileSystemInfo.LinkTarget; verify current API semantics before use. |

**Non-negotiable cleaner invariants:**

- Scan is read-only. No deletion, move, truncation or metadata mutation during discovery.
- Every candidate is constrained to an explicitly approved category/root. Resolve and validate paths; reject path traversal and unexpected volume/root changes.
- Do not recurse through reparse points. Unknown reparse tags, junctions, mount points, symbolic links, cloud placeholders and filesystem-filter cases are skipped unless a separately reviewed implementation proves safe behavior.
- Revalidate identity, attributes, root containment, exclusions and eligibility immediately before an operation. A scan-time path string is not sufficient authorization to delete later.
- Prefer handle-based Win32 operations when path-based APIs cannot establish required safety properties. Document exact handle flags, sharing modes and race assumptions.
- Locked, inaccessible, changed, disappearing or ambiguous items are skipped and reported. Partial success is normal; destructive retries are not.
- No shell wildcard deletion, cmd.exe, PowerShell or external cleaner commands.
- Tests cover junctions, directory/file symlinks, dangling links, mount points, reparse-point loops, paths replaced between scan and execution, locked files, ACL denial, long paths, Unicode paths, cancellation and partial failure.
- If safe handling cannot be demonstrated, skip the case. “Works on my machine” is not an acceptance criterion.

Runtime issue pages are regression-test leads: a managed convenience API is not automatically a sufficient security boundary for a destructive cleaner.

## 4. Startup Manager

| Reference | How Eclipse SC uses it |
|---|---|
| [Configure startup applications in Windows](https://support.microsoft.com/en-us/windows/experience/startup-boot/configure-startup-applications-in-windows) | User-facing Windows behavior and documented Run-key locations; align product expectations with Windows Settings. |
| [Run and RunOnce registry keys](https://learn.microsoft.com/en-us/windows/win32/setupapi/run-and-runonce-registry-keys) | API-level description of per-user/per-machine Run and RunOnce entries. |
| [Sysinternals Autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns) | Reference utility for breadth of Windows autostart locations. Eclipse SC 1.0.0 deliberately supports a narrow allowlist, not Autoruns' full surface. |

**Project rule:** 1.0.0 must not imply it manages every Windows auto-start mechanism. Enumerate only explicitly supported sources. Keep services, drivers, boot/logon extensions, security products, scheduled tasks and unknown registry locations outside scope unless a later ADR and threat review approve them. Disable/restore must preserve the exact original value and data, verify the postcondition and provide recovery.

## 5. Monitoring, diagnostics and performance

| Reference | How Eclipse SC uses it |
|---|---|
| [Windows Performance Counters](https://learn.microsoft.com/en-us/windows/win32/perfctrs/about-performance-counters) | Understand supported system metrics and sampling limitations. Microsoft notes these counters are for administrative/diagnostic collection, not high-frequency profiling. |
| [Performance Counters portal](https://learn.microsoft.com/en-us/windows/win32/perfctrs/performance-counters-portal) | API and counter reference for CPU, memory and disk metrics. |
| [.NET diagnostics tools overview](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/tools-overview) | Visual Studio profiler, dotnet-counters, dotnet-trace, dotnet-dump and related tools for measured performance and memory investigations. |
| [.NET diagnostics overview](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/) | Diagnostic workflow for CPU, memory, exceptions, deadlocks and observability. |

**Project rule:** Dashboard metrics must be labeled with source, units, sampling interval and availability. Avoid claiming a single metric represents overall PC health. Do not poll high-frequency counters without a measured need; keep collection bounded and cancellable. Never advertise “optimization” based on unverified benchmarks.

## 6. Testing and quality

| Reference | How Eclipse SC uses it |
|---|---|
| [Testing in .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/) | Distinguish unit, integration and load tests; run tests from the CLI in CI. |
| [Unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices) | Keep unit tests isolated from filesystem/database infrastructure; use explicit dependencies and descriptive scenarios. |
| [xUnit tutorial for .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit) | Reference for test projects and dotnet test; framework selection remains an ADR/build-baseline decision. |
| [MSTest overview](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-intro) | Alternative first-party test framework; evaluate against current tooling before choosing. |

**Project rule:** separate pure unit tests from Windows integration tests. Destructive filesystem tests run only in isolated temporary roots created by the test harness. Tests assert both what changed and what did not change. CI green is necessary, not sufficient: release candidates also need Windows 11 runtime verification, upgrade/uninstall tests and manual UX/accessibility review.

## 7. Books and deeper study

- **Windows Internals, 7th Edition, Part 1** — Pavel Yosifovich, Alex Ionescu, Mark Russinovich, David Solomon. Processes, threads, memory, I/O and security fundamentals. [Microsoft Learn book overview](https://learn.microsoft.com/en-us/sysinternals/resources/windows-internals) · [Microsoft Press](https://www.microsoftpressstore.com/store/windows-internals-part-1-system-architecture-processes-9780133986488)
- **Windows Internals, 7th Edition, Part 2** — Andrea Allievi, Mark E. Russinovich, Alex Ionescu, David A. Solomon. Startup/shutdown, registry, management, diagnostics, ETW, cache manager and filesystems. [Microsoft Press](https://www.microsoftpressstore.com/store/windows-internals-part-2-9780135462409). The edition primarily covers Windows 10/Server generations through 2021, so it is conceptual background rather than a Windows 11 API contract.

These books are conceptual references, not current API contracts. Their primary OS coverage predates current Windows 11 builds. For implementation, verify every API and behavior against current Microsoft Learn and a reproducible test on the supported Windows build.

## 8. Forums, issue trackers and practitioner discussions

These sources are deliberately classified as **secondary**:

- [Stack Overflow — symbolic link detection in .NET](https://stackoverflow.com/questions/1485155/check-if-a-file-is-real-or-a-symbolic-link): practical .NET API discussion. Verify against current .NET API documentation.
- [Stack Overflow — safe directory-tree deletion with links/junctions](https://stackoverflow.com/questions/20594498/how-to-handle-symbolic-links-and-junction-while-deleting-or-coping-a-folder-tree): use to expand the cleaner's adversarial test matrix, not as code to copy.
- [dotnet/runtime issue #86249](https://github.com/dotnet/runtime/issues/86249): confirmed recursive deletion/junction bug; closed with a fix targeted at .NET 11. Check whether a fix is available in the exact runtime servicing line before relying on it.
- [dotnet/runtime issue #52666](https://github.com/dotnet/runtime/issues/52666): traversal and reparse-point cycle discussion.
- [Reddit r/dotnet — WPF architecture discussion](https://www.reddit.com/r/dotnet/comments/1g0e6h3/substitute_of_clean_architecture_in_wpf_c/): practitioner opinions about MVVM and layering. Anecdotal, not architecture authority.
- [Reddit r/dotnet — local-first .NET 10/WPF utility discussion](https://www.reddit.com/r/dotnet/comments/1tmgp3l/i_built_a_localfirst_windows_utility_in_net_10/): a practitioner case study with a linked public repository. Treat feature and safety claims as unverified until source review and independent testing; do not copy implementation blindly.

Community pages can change, disappear or contain incorrect answers. Record the date accessed and the specific claim used in a feature engineering note. Never cite a discussion as proof that an API is safe.

## 9. Research-to-implementation workflow

For every non-trivial Windows operation:
1. Write the user-visible requirement and exact behavior the operation must guarantee.
2. Identify the official Windows/.NET API contract and supported OS/runtime versions.
3. Read relevant security notes, limitations, return values, error codes and known issues.
4. Search maintained runtime/source issue trackers and practitioner discussions for failure modes.
5. Convert every credible failure mode into a test or an explicit unsupported/skip condition.
6. Prototype in an isolated test harness. Do not begin with production code.
7. Document the selected API, rejected alternatives, assumptions and recovery behavior in an ADR or feature spec.
8. Implement behind a narrow interface; keep Windows-specific calls in Infrastructure.
9. Add unit, integration, regression and failure-path tests. Verify on the actual supported Windows build.
10. Update this library when sources change, a new issue is found, or a reference becomes obsolete.

## 10. Review and maintenance

- Re-check .NET support policy and Windows API documentation before every release.
- Review linked runtime issues before upgrading the .NET runtime.
- Add a Last checked date and reason when a source materially informs an implementation.
- Mark superseded sources as historical; do not silently delete evidence behind a decision.
- A reference is not “approved” merely because it appears here. Approval belongs to a feature spec/ADR with test evidence.
- The library is not exhaustive. Add sources relevant to an actual Eclipse SC subsystem, not links collected for volume.
