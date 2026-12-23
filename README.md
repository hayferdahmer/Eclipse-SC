# Eclipse SC

**Eclipse System Care** — настольное приложение для Windows 11 x64: понятная диагностика состояния компьютера и безопасные инструменты обслуживания без скрытых системных изменений.

> **Текущее состояние:** документальная миграция на Tauri 2 + Rust + TypeScript утверждена и фиксируется в `main`. Новый runtime, UI и installer ещё не реализованы. Старый WPF/.NET skeleton сохранён в `archive/wpf-prototype/` как историческая база, а не как активная архитектура.

## Технологический стек 1.0.0

- Tauri 2 + Rust stable (Windows MSVC toolchain).
- React + TypeScript + Vite.
- CSS variables + Tailwind CSS; shadcn/ui — выборочно.
- Lucide icons; Recharts для графиков, если они нужны конкретному экрану.
- JSON для небольших локальных настроек; SQLite не входит в 1.0.0.
- Rust: `cargo fmt --check`, `cargo clippy`, `cargo test`.
- Frontend: Vitest + Testing Library; E2E: Playwright.
- Windows installer: NSIS `.exe`, установка для текущего пользователя без обязательного UAC.
- GitHub Actions.

Подробности: [ADR-0005](docs/architecture/ADR/0005-tauri2-rust-typescript.md).

## Scope версии 1.0.0

1. Dashboard: ОС, CPU, RAM, диски и понятные состояния загрузки/ошибки/недоступности данных.
2. System: базовая информация об ОС и оборудовании.
3. Startup: read-only просмотр поддерживаемых записей автозагрузки.
4. Settings: тема, язык и локальные настройки.
5. About: версия, лицензии и информация о приложении.
6. NSIS installer: установка, запуск, обновление и удаление на чистой Windows 11 x64.

Cleaner, удаление файлов, Registry cleaner, RAM optimizer, изменение системных параметров и отключение автозагрузки не входят в 1.0.0. Полный перечень — [Release Scope](docs/product/RELEASE_1.0.0_SCOPE.md).

## Архитектура и структура

См. [System Overview](docs/architecture/SYSTEM_OVERVIEW.md), [Repository Structure](docs/architecture/REPOSITORY_STRUCTURE.md), [Security Model](docs/architecture/SECURITY_MODEL.md) и [Roadmap](docs/roadmap/ROADMAP.md).

Целевая структура приложения — `apps/desktop/` с React frontend и `src-tauri/` с Rust Core. Документы описывают целевое состояние; отсутствие файлов в дереве означает, что реализация ещё не создана.

## Документация

- [Product Vision](docs/product/PRODUCT_VISION.md)
- [Release 1.0.0 Scope](docs/product/RELEASE_1.0.0_SCOPE.md)
- [System Architecture](docs/architecture/SYSTEM_OVERVIEW.md)
- [Repository Structure](docs/architecture/REPOSITORY_STRUCTURE.md)
- [Security Model](docs/architecture/SECURITY_MODEL.md)
- [Architecture Decision Records](docs/architecture/ADR/README.md)
- [Development Workflow](docs/development/WORKFLOW.md)
- [Test Strategy](docs/quality/TEST_STRATEGY.md)
- [Design System](docs/design/DESIGN_SYSTEM.md)
- [Asset Policy](docs/design/ASSET_POLICY.md)
- [Asset Register](docs/design/ASSET_REGISTER.md)
- [Roadmap](docs/roadmap/ROADMAP.md)
- [Subscription and Licensing Specification](docs/product/SUBSCRIPTION_AND_LICENSING_SPECIFICATION.md) — future commercial specification; not implemented in 1.0.0.

## Development status

Документация не является доказательством реализации. Функция считается готовой только после реализации, тестов, review и подтверждения на целевой Windows-системе. Не заявлять installer, метрики, UI или системные операции как работающие до соответствующей проверки.
