# Tauri scaffold verification — 2026-12-24

## Scope

Initial Tauri 2 + Rust + React/TypeScript scaffold committed to `main`.

## Included

- React + TypeScript + Vite desktop frontend.
- Tauri 2 host with one typed `get_app_info` command.
- Minimal main-window capability allowlist.
- Dark Eclipse SC shell with explicit unavailable states for unimplemented telemetry.
- Rust unit test and frontend Vitest unit tests.
- GitHub Actions frontend checks and Windows Rust/NSIS build job.
- NSIS current-user installer configuration.

## Verification status

This report records the configured automated checks, not their outcome. The workflow has to run on GitHub Actions after the commit is pushed. No local Windows build, installer execution, clean-machine install, or runtime metric verification is claimed here.

## Known bootstrap limitation

The initial scaffold pins direct npm dependency versions but does not yet commit generated transitive `package-lock.json` or `Cargo.lock`. CI generates both during each run and uploads them as a short-lived artifact. This is a temporary bootstrap arrangement, not the desired final supply-chain state. The generated lockfiles must be committed after the first successful dependency resolution and reviewed for licenses/advisories.

## Next verification

1. Confirm GitHub Actions starts and both jobs complete.
2. Resolve any Tauri/Rust/NSIS integration failures from actual logs.
3. Download and commit the generated npm and Cargo lockfiles; then remove lockfile regeneration from CI and use `npm ci` / `cargo --locked`.
4. Download the NSIS artifact and test install/launch/uninstall on clean Windows 11 x64.
