# Eclipse SC

**Eclipse System Care** — Windows-приложение для диагностики и безопасного обслуживания компьютера. Очистка файлов не входит в объём версии 1.0.0; см. [объём релиза](docs/product/RELEASE_1.0.0_SCOPE.md).

Текущий этап: первый вертикальный срез WPF Shell + Dashboard — read-only сведения об ОС, CPU, RAM и фиксированных локальных дисках. GitHub Actions run #39 прошёл на PR head `b94b9a96bb6f880cd3e04fa1b97c72a1ef9cd283`; последующая коррекция расчёта свободного места дисков ожидает отдельного CI. Проверка на чистой Windows 11 x64 клиентской системе ещё ожидается. Startup Manager и другие функции обслуживания пока не реализованы. Документация в репозитории — источник истины.

## Принципы
- Safety first: scan и preview до удаления.
- User control: никаких скрытых изменений.
- Least privilege: UI без elevation; права выдаются только конкретной операции.
- Local-first: данные локальные, telemetry не включена по умолчанию.
- Documented development: решения, требования, тесты и релизные отчёты хранятся здесь.
- Verified functionality: функция готова только после реализации, тестов и актуализации документации.
- Read-only first: Dashboard не меняет настройки Windows и не требует elevation.

## Технологии
C# / .NET 10 LTS, WPF + MVVM, modular monolith, SQLite (будет добавлена вместе с persistence feature), Windows APIs, GitHub Actions.

## Сборка

Требуется .NET 10 SDK и Windows для сборки WPF-проекта.

```powershell
dotnet restore EclipseSC.sln
dotnet build EclipseSC.sln --configuration Release --no-restore
dotnet test EclipseSC.sln --configuration Release --no-build --no-restore
```

GitHub Actions выполняет restore, format verification, Release build и baseline tests на Windows runner. Успешная сборка на hosted runner не заменяет финальную проверку на поддерживаемой Windows 11 клиентской системе.

## Документация
- [Видение продукта](docs/product/PRODUCT_VISION.md)
- [Объём 1.0.0](docs/product/RELEASE_1.0.0_SCOPE.md)
- [Спецификация подписок, лицензирования и программы лояльности](docs/product/SUBSCRIPTION_AND_LICENSING_SPECIFICATION.md)
- [Исследование рынка и цен подписок](docs/research/SUBSCRIPTION_MARKET_RESEARCH.md)
- [Архитектура](docs/architecture/SYSTEM_OVERVIEW.md)
- [Структура репозитория](docs/architecture/REPOSITORY_STRUCTURE.md)
- [Модель безопасности](docs/architecture/SECURITY_MODEL.md)
- [ADR](docs/architecture/ADR/README.md)
- [Git workflow](docs/development/WORKFLOW.md)
- [Политика документации](docs/development/DOCUMENTATION_POLICY.md)
- [Тестовая стратегия](docs/quality/TEST_STRATEGY.md)
- [Аудит готовности 1.0.0](docs/quality/RELEASE_READINESS_AUDIT_1.0.0.md)
- [Инженерные референсы](docs/research/ENGINEERING_REFERENCES.md)
- [Политика технического исследования](docs/research/RESEARCH_POLICY.md)
- [Дизайн-система](docs/design/DESIGN_SYSTEM.md)
- [Политика сторонних ассетов](docs/design/ASSET_POLICY.md)
- [Реестр ассетов](docs/design/ASSET_REGISTER.md)
- [Roadmap](docs/roadmap/ROADMAP.md)
- [Политика версий и план релизов](docs/roadmap/VERSIONING_AND_RELEASE_ROADMAP.md)

Референсы UX: CCleaner, Advanced SystemCare и другие утилиты. Изучаем сценарии и удобство, не копируем код, графику, тексты или брендинг. Не реализованные функции не описываем как доступные.

Лицензия пока не выбрана. Не копировать защищённые материалы сторонних продуктов.
