# Development workflow

## Main branch

`main` is the canonical source of truth. For the current architecture/documentation migration, the user explicitly requested direct commits to `main`; no migration branch or Draft PR is created. Do not force-push, rewrite history, or delete branches. For future work, use a short-lived branch and PR when the user requests review isolation; otherwise follow the user's explicit repository workflow instruction.

## Work sequence

1. Read README, roadmap, relevant feature scope, ADR and security requirements.
2. Confirm the active target stack and current repository state before editing.
3. Define acceptance criteria and failure states before implementation.
4. Implement a narrow vertical slice; do not create placeholder features that appear functional.
5. Add tests for success, failure, cancellation and unsupported states.
6. Update documentation and changelog in the same change.
7. Run all relevant checks locally/CI and inspect the exact diff.
8. Record the commit SHA and evidence. Never infer a passing result from a submitted workflow.

## Current toolchain target

- Rust stable with Windows MSVC target.
- Node.js LTS compatible with the pinned frontend toolchain.
- Tauri 2, React, TypeScript and Vite.
- Rust: `cargo fmt --check`, `cargo clippy -- -D warnings`, `cargo test`.
- Frontend: pinned package manager lockfile, typecheck, lint, Vitest.
- E2E: Playwright on Windows where desktop runtime integration is required.

Exact versions must be pinned in repository files during scaffold implementation. Do not install dependencies or create lockfiles as part of a docs-only change.

## Security and dependency review

- Tauri commands are narrow, typed and explicitly registered.
- Never expose arbitrary shell/PowerShell/process execution or generic filesystem/registry paths.
- Keep Tauri capabilities minimal and window-scoped.
- Review crate/npm package maintenance, advisories, license and transitive dependencies.
- No admin elevation, broker or persistent service in 1.0.0.

## Commit conventions

Use Conventional Commits: `docs(architecture): ...`, `feat(dashboard): ...`, `fix(startup): ...`, `test(ipc): ...`, `chore(ci): ...`. Keep commits focused. Do not claim tests ran unless their output was observed.

## Release gates

CI green on the exact release commit; no Critical/High security or data-loss defects; test results published; clean Windows 11 x64 installer verification complete; SHA-256/SBOM recorded; signing status accurately stated.
