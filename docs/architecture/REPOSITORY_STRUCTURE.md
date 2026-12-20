# Repository structure

Целевая структура. Каталоги и проекты добавляются вместе с реальной реализацией; не создавать пустые папки, фиктивные классы или заглушки только ради дерева.

```text
Eclipse-SC/
├── .github/ (workflows/, ISSUE_TEMPLATE/, PULL_REQUEST_TEMPLATE.md, CODEOWNERS)
├── docs/
│   ├── product/ (vision, release scope, requirements/<feature-id>/)
│   ├── design/ (design system, asset policy, asset register)
│   ├── architecture/ (system overview, security, data, diagrams, ADR/)
│   ├── development/ (workflow, documentation policy, standards/)
│   ├── quality/ (test strategy, test-plans/, verification/)
│   ├── roadmap/ (ROADMAP.md)
│   └── releases/<version>/
├── src/
│   ├── EclipseSC.Desktop/ (Bootstrap, Navigation, Views, ViewModels, Controls, Themes, Resources)
│   ├── EclipseSC.Domain/ (Cleanup, Startup, SystemOverview, Shared)
│   ├── EclipseSC.Application/ (Abstractions, Features/<feature>/, Behaviors)
│   ├── EclipseSC.Infrastructure.Windows/ (FileSystem, Startup, SystemInfo, Performance, Sensors)
│   ├── EclipseSC.Infrastructure.Persistence/ (Sqlite, Migrations, Repositories)
│   ├── EclipseSC.Contracts/ (Broker)
│   └── EclipseSC.PrivilegedBroker/ (Ipc, Authorization, Operations, Validation)
├── tests/ (Domain.Tests, Application.Tests, Infrastructure.Windows.Tests, Persistence.Tests, Architecture.Tests, Security.Tests, IntegrationTests)
├── tools/scripts/
├── packaging/ (installer, assets, signing)
├── .editorconfig
├── .gitignore
├── Directory.Build.props
├── Directory.Packages.props
├── EclipseSC.sln
├── global.json
├── CHANGELOG.md
├── CONTRIBUTING.md
├── SECURITY.md
└── README.md
```

## Правила
Runtime code только в src; тесты только в tests. Desktop не обращается напрямую к Registry/FileSystem для бизнес-операций. Вся очистка проходит через Application policy и Windows adapters. Broker не содержит UI, сетевого клиента, updater или универсального shell. Не создавать отдельный проект на каждую мелкую функцию. Build output, локальные базы, логи, signing keys и release binaries не коммитятся. README в подпапках добавляется только при самостоятельных правилах/контракте каталога.
