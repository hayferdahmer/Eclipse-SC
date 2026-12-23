# Repository structure

This is the **target structure** for the approved Tauri 2 + Rust + TypeScript implementation. It is a plan, not a statement that these directories or application files have already been created.

```text
Eclipse-SC/
├── .github/
│   └── workflows/
│       └── ci.yml
├── apps/
│   └── desktop/
│       ├── src/
│       │   ├── app/
│       │   ├── components/
│       │   ├── features/
│       │   │   ├── dashboard/
│       │   │   ├── system/
│       │   │   ├── startup/
│       │   │   └── settings/
│       │   ├── hooks/
│       │   ├── lib/
│       │   └── styles/
│       ├── src-tauri/
│       │   ├── capabilities/
│       │   ├── permissions/
│       │   ├── src/
│       │   │   ├── commands/
│       │   │   ├── application/
│       │   │   ├── domain/
│       │   │   ├── infrastructure/
│       │   │   │   └── windows/
│       │   │   └── persistence/
│       │   ├── Cargo.toml
│       │   └── tauri.conf.json
│       ├── package.json
│       ├── tsconfig.json
│       └── vite.config.ts
├── assets/
│   ├── branding/
│   └── third-party/
├── docs/
│   ├── architecture/ADR/
│   ├── design/
│   ├── development/
│   ├── product/
│   ├── quality/
│   ├── research/
│   ├── roadmap/
│   └── security/
├── scripts/
├── tests/
│   └── e2e/
├── .editorconfig
├── .gitignore
├── CHANGELOG.md
├── package.json
└── README.md
```

## Ownership and dependency direction

- React feature folders own page-level UI and view state.
- Shared components contain reusable presentation only; no direct Windows access.
- Tauri commands form the only frontend-to-native boundary and expose typed, explicitly registered operations.
- Rust `application` orchestrates use cases; `domain` contains platform-independent rules.
- Rust `infrastructure/windows` implements narrowly scoped Windows readers.
- Rust `persistence` handles only approved local settings in 1.0.0.
- E2E tests exercise the packaged UI flows; unit tests stay close to their owning Rust/frontend module.

## Repository policy

- Keep one desktop application; do not introduce microservices or a separate Windows service.
- Do not create generic `common`, `utils` or abstraction layers without demonstrated reuse.
- Pin package and crate versions; review maintenance, security and licenses before adding dependencies.
- Generated build output, installers, local databases and secrets are not committed.
- The former .NET/WPF skeleton is preserved in `archive/wpf-prototype/` for historical reference and is not an active project.
