# Security model

## Security objectives

Eclipse SC must not damage user data, silently change Windows configuration, or expose broad native capabilities to frontend code. The 1.0.0 application is read-only with respect to system configuration.

## Trust boundaries

1. **Frontend (React/WebView):** presentation layer; treat all frontend input as untrusted.
2. **Tauri IPC:** explicit allowlist of typed commands; validate every argument and bound every result.
3. **Rust application/domain:** enforce product rules and stable error handling independently of the UI.
4. **Windows infrastructure:** read only the OS information required by approved features.
5. **Local settings:** per-user data, versioned JSON; no secrets.

## Least privilege

- Run as the current interactive user; no mandatory administrator elevation.
- No privileged broker, Windows service, driver or scheduled task.
- Do not request UAC merely to read dashboard or startup inventory.
- If a future feature requires elevation, it is outside this ADR and needs separate product approval, threat model and security ADR.

## Tauri hardening

- Register only commands used by implemented features.
- Scope capabilities to the main window and minimum required permissions.
- Do not enable shell, arbitrary process execution, broad filesystem access, arbitrary URL opening or generic OS plugins by default.
- Do not accept arbitrary paths, registry keys, executable names or command lines from the frontend.
- Validate identifiers, ranges and enum values in Rust even when TypeScript types exist.
- Keep CSP restrictive; avoid remote content and remote scripts.
- Pin dependencies and review advisories, provenance and licenses.
- Treat plugin permissions as security-sensitive code changes.

## 1.0.0 operation policy

Dashboard, System and Startup are read-only. Startup inventory is restricted to documented, supported sources. Unknown entries remain unknown; they are not labelled safe, enabled or disabled based on assumptions.

No file cleanup/deletion, registry repair, startup mutation, service/driver control, Defender/firewall/UAC changes, pagefile or power-plan changes are allowed in 1.0.0.

## Local privacy

- No account, cloud backend, telemetry, advertising or remote control.
- Do not collect file contents, credentials, browser cookies, sessions or tokens.
- Settings stay in the current user's application data directory.
- Logs, if introduced, must be bounded and avoid sensitive paths by default.

## Future Cleaner — blocked

The existing Cleaner catalog, threat model and harness documents are research/design material only. They do not authorize production deletion code. Any future Cleaner requires a separate scope decision, reviewed threat model, isolated test harness, negative tests, same-object verification and disposable Windows 11 evidence.

## Release supply chain

Public production artifacts require dependency/license review, reproducible release metadata where practical, SHA-256 checksums, SBOM and code-signing status disclosure. Never claim an artifact is signed until the signature is verified.
