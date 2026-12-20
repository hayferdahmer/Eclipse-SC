# Repository structure

Initial solution skeleton added in PR: Windows WPF desktop executable, platform-neutral Domain/Application/Contracts, Windows and Persistence infrastructure adapters, and a baseline test project. Directories are created only when they contain real project or source files.

```text
Eclipse-SC/
├── .github/workflows/ci.yml
├── docs/
│   ├── product/
│   ├── design/
│   ├── architecture/ADR/
│   ├── development/
│   ├── quality/
│   ├── research/
│   ├── roadmap/
│   └── releases/
├── src/
│   ├── EclipseSC.Desktop/
│   ├── EclipseSC.Domain/
│   ├── EclipseSC.Application/
│   ├── EclipseSC.Infrastructure.Windows/
│   ├── EclipseSC.Infrastructure.Persistence/
│   └── EclipseSC.Contracts/
├── tests/
│   └── EclipseSC.Baseline.Tests/
├── Directory.Build.props
├── Directory.Packages.props
├── EclipseSC.sln
├── global.json
├── CHANGELOG.md
└── README.md
```

## Dependency direction

- Domain has no project dependencies.
- Application references Domain and Contracts.
- Infrastructure.Windows references Application and Contracts.
- Infrastructure.Persistence references Application and Domain.
- Desktop is the composition root and references Application and the infrastructure adapters.
- Tests reference only what their scenario requires.
- PrivilegedBroker is deliberately not included yet: no approved 1.0.0 operation currently requires elevation.

No feature implementation, database package, logging framework, DI container, installer, broker or cleaner logic is introduced by this skeleton. Add each only with an approved feature requirement and documented dependency decision.
