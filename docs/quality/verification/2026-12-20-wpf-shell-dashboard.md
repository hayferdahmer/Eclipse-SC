# WPF Shell + Dashboard — verification report

Status: GitHub Actions run #39 passed on PR head `b94b9a96bb6f880cd3e04fa1b97c72a1ef9cd283`. The run completed Restore, Verify formatting, Build Release, Run tests, and Upload test results on Microsoft Windows Server 2025 (10.0.26100), using .NET SDK 10.0.405. A subsequent disk-capacity accuracy correction is now on the PR branch and requires its own CI run. Clean Windows 11 x64 client verification remains pending; merge remains blocked until that check is recorded.

## Scope

This vertical slice adds the first user-facing Eclipse SC workflow:

- WPF application shell with a dark, token-based theme and a dashboard page.
- Explicit composition root in the Desktop application.
- MVVM dashboard state and asynchronous refresh command.
- Application use case and provider port for system overview.
- Windows adapter for OS identity, processor name/count and sampled CPU utilization, physical memory, and fixed local drives.
- Loading, success, empty-drive, and error states.
- Application/domain tests using a fake provider.

## Safety and privacy

- Read-only collection only; no system settings, startup entries, services, or files are changed.
- No elevation, broker, telemetry, account, network call, or persistence dependency.
- Drive enumeration skips volumes that are not ready or cannot be queried.
- Unsupported/unavailable processor identity is displayed as unavailable rather than fabricated.
- A failed overall provider call is surfaced as a dashboard error; no synthetic metrics are substituted.
- Drive occupancy is calculated from total capacity and total free space, not user-quota-limited available free space.

## Verification boundary

Run #39 was associated with PR #5 and checked out merge commit `8e5c3347aa45765a7988590a2f16a520af7c1549`, which included PR head `b94b9a96bb6f880cd3e04fa1b97c72a1ef9cd283`. All listed CI steps passed. The runner was Windows Server 2025 (10.0.26100), not a clean Windows 11 client installation.

The current branch contains a follow-up correction to use `DriveInfo.TotalFreeSpace`; its CI result is pending. A clean Windows 11 x64 client check, including UI/DPI and actual metric behavior, remains required before merge. This report does not certify performance-counter accuracy across all Windows editions or hardware configurations.
