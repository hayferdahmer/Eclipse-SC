# Eclipse SC

**Eclipse System Care** — настольное приложение для Windows 11 x64: понятная диагностика состояния компьютера и безопасные инструменты обслуживания без скрытых системных изменений.

> **Текущее состояние:** документальная миграция на Tauri 2 + Rust + TypeScript завершена; минимальный рабочий Tauri/React/Rust каркас создан в `main`. Полноценные системные провайдеры, основные экраны и проверка установщика на чистой Windows ещё впереди. Старый WPF/.NET skeleton сохранён в `archive/wpf-prototype/` как историческая база.

## Технологический стек 1.0.0

- Tauri 2.13.1 + Rust stable (MSRV 1.92, Windows MSVC toolchain).
- React 19.3.1 + TypeScript 7.0.2 + Vite 8.4.5.
- CSS variables + Tailwind CSS; shadcn/ui — выборочно.
- Lucide icons; Recharts для графиков, если они нужны конкретному экрану.
- JSON для небольших локальных настроек; SQLite не входит в 1.0.0.
- Rust: `cargo fmt --check`, `cargo clippy -- -D warnings`, `cargo test`.
- Frontend: TypeScript, Vitest; E2E: Playwright на последующих этапах.
- Windows installer: NSIS `.exe`, установка для текущего пользователя без обязательного UAC.
- GitHub Actions: frontend checks и Windows native/build pipeline.

## Что уже есть в каркасе

- React shell с навигацией и базовой компоновкой.
- Tauri 2 host и минимальная capability allowlist.
- Типизированная команда `get_app_info` для проверки связи frontend ↔ Rust.
- Явные состояния ожидания: CPU/RAM/Disk не подменяются демонстрационными значениями.
- Базовый Rust unit test и frontend Vitest test.
- CI для typecheck, frontend tests, Rust fmt/clippy/tests и NSIS build.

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

Активный desktop-код находится в `apps/desktop/`: React frontend и `src-tauri/` Rust Core. Старый WPF/.NET prototype изолирован в архиве и не участвует в активном build.

## Локальная разработка

Требуются Node.js 24, Rust stable (MSRV 1.92) с MSVC toolchain и Windows 11 для запуска native-приложения. Для первичной установки зависимостей из корня репозитория:

```powershell
npm install
npm run dev
```

Frontend checks:

```powershell
npm run typecheck --workspace @eclipse-sc/desktop
npm run test --workspace @eclipse-sc/desktop
npm run build --workspace @eclipse-sc/desktop
```

Rust checks из `apps/desktop/src-tauri`:

```powershell
cargo fmt --all -- --check
cargo clippy --all-targets -- -D warnings
cargo test
```

Запуск desktop dev shell из `apps/desktop`:

```powershell
npm run tauri -- dev
```

Создание NSIS installer:

```powershell
npm run tauri -- build --bundles nsis
```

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

Каркас создан, но CI ещё должен подтвердить сборку. Системные метрики, Startup inventory, Settings persistence и production installer lifecycle пока не реализованы. Не заявлять их как работающие до соответствующей проверки.
