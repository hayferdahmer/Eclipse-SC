# Eclipse SC — versioning and release roadmap

> Status: proposed product roadmap. Only 1.0.0 scope is currently defined as a release boundary. Later version targets are planning candidates, not promises or implementation authorization.

## Versioning policy

Eclipse SC uses Semantic Versioning: `MAJOR.MINOR.PATCH`.

- **PATCH** (`1.0.x`): compatible bug fixes, reliability improvements, security fixes, documentation corrections and dependency updates. No new feature families or breaking behavior.
- **MINOR** (`1.x.0`): backward-compatible user-facing capabilities, optional integrations and expanded supported workflows. Existing user data and settings remain compatible or are migrated safely.
- **MAJOR** (`2.0.0`): deliberate breaking changes to product behavior, data formats, platform baseline, licensing model or architecture that cannot be introduced compatibly.

Before the first public release, development builds may use `0.x` or prerelease labels. Do not publish a stable version number until its release gates pass. Version numbers are not calendar deadlines.

## 1.0.0 — Safe core release

**Goal:** a useful, local-first Windows 11 x64 system-care application that explains system state and offers carefully constrained startup management. It is not a one-click optimizer and does not delete user files.

### Included

1. **Application shell**
   - WPF + MVVM shell, navigation, consistent design system.
   - Loading, empty, unavailable and error states.
   - Keyboard accessibility, DPI scaling and basic screen-reader support.
   - Unelevated desktop process and clear user-facing status.

2. **Dashboard / system overview**
   - Windows edition/version/build and architecture.
   - CPU model, logical processor count and current utilization.
   - Physical memory total, used and available.
   - Fixed local volumes total/free/used.
   - Explicit unavailable/error states; no fabricated readings.

3. **Startup Manager**
   - Read-only inventory of explicitly documented and supported startup sources.
   - Entry name, publisher/path where safely available, source and enabled state.
   - Enable/disable only for reviewed allowlisted entry types.
   - Confirmation, durable pre-change backup, rollback and post-change verification.
   - Preserve services, drivers, security/system tasks and unknown entries.

4. **Settings and privacy**
   - Local user preferences and theme.
   - Privacy controls and bounded local diagnostics.
   - SQLite only after persistence schema, migration and corruption-recovery behavior are reviewed.

5. **Activity and reports**
   - History of real operations and their actual outcomes.
   - Error/skip reasons and diagnostic export preview.
   - Redaction of personal paths; no collection of file contents.

6. **Delivery and trust**
   - Release build and installer/update/uninstall verification.
   - Authenticode signing and timestamping for public production artifacts.
   - SHA-256 checksums, dependency inventory/SBOM and release verification report.
   - Clean Windows 11 x64 verification.

### Explicit exclusions

- No Cleaner, file cleanup or deletion of any category.
- No registry cleaner/repair, RAM optimizer, FPS booster or automatic system tweaks.
- No modifying services, drivers, Defender, firewall, UAC, pagefile, power plans or BCD.
- No permanent Windows service or always-elevated application.
- No account, cloud dependency, advertising or telemetry by default.
- No paid license activation requirement in 1.0.0; the core application remains local-first.

**1.0.0 release gate:** every advertised feature implemented and tested; no unresolved Critical/High security or data-loss defects; green CI on the exact release commit; Startup rollback demonstrated for every enabled mutation type; installation/update/uninstall verified; signed public artifact and checksum verified; clean Windows 11 x64 report published. No release tag before all gates pass.

## 1.0.x — Stabilization

Patch releases only:
- Fix defects found after real-world use.
- Respond to security advisories and update dependencies.
- Improve compatibility within the declared Windows support matrix.
- Improve diagnostics, accessibility and reliability without changing established workflows.
- Publish a clear changelog and verification evidence for each patch.

## 1.1.0 — Monitoring expansion (candidate)

Potential scope after 1.0.0:
- Dedicated System Monitor view with live CPU, memory and disk activity.
- Configurable sampling/refresh behavior and bounded history.
- Sensor availability detection; unsupported sensors shown as unavailable.
- Resource use and sampling overhead tests.

This version is not approved for implementation until its metric definitions, hardware support and performance budgets are specified.

## 1.2.0 — Diagnostics and maintenance workflow expansion (candidate)

Potential scope:
- Richer activity history and diagnostic reports.
- More detailed startup inventory and safe recovery UX, only for independently reviewed entry types.
- Export/import of user settings with schema validation and recovery.
- Further accessibility, localization and usability improvements.

No new system mutation is implied by this milestone.

## 1.3.x — Compatibility and security maturity (candidate)

Potential scope:
- Additional supported Windows builds only after compatibility testing.
- More robust update verification and recovery.
- Expanded security automation, dependency provenance and independent review.
- Enterprise deployment considerations only if there is a concrete requirement.

## 2.0.0 — Commercial platform evolution (candidate, not committed)

A future commercial edition may introduce:
- Separate Eclipse Licensing service and administration portal.
- Signed license entitlements, 30-day subscriptions/trials, renewals and revocation.
- Device activation limits and transfer workflow.
- Offline grace policy and clear expired-license behavior.
- Secure software update channel and stronger release provenance.

The desktop application must remain safe if the licensing service is unavailable or a license expires. Licensing must never block access to user-owned settings/reports or trigger destructive cleanup. Server-side signing secrets must never be embedded in the desktop binary. The exact version boundary depends on a separate architecture, privacy, threat-model and operational review; licensing is not part of 1.0.0.

## Cleaner — separately gated, no version assigned

Cleaner is deliberately not assigned to 1.1, 1.2 or 2.0. A future Cleaner release requires a separate product decision, approved category catalog, threat model, isolated Windows harness, disposable Windows 11 VM evidence and explicit production implementation authorization. One category does not authorize another. If safe same-object mutation cannot be proven, the operation must be skipped.

## Release governance

- Each release has a scoped milestone, acceptance criteria, tests, changelog and verification report.
- The roadmap is not a promise that every candidate will ship.
- A feature moves to **Verified** only with relevant automated and platform evidence.
- A feature moves to **Released** only after its release tag and published artifact are verified.
- Security fixes may be backported to supported release lines.
- Never weaken tests, hide failures or claim a release is secure against all possible vulnerabilities.
