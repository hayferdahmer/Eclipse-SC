# Eclipse SC

**Eclipse System Care** — Windows-приложение для безопасного обслуживания, очистки, диагностики и последующей оптимизации компьютера.

Текущий этап: проектирование и подготовка фундамента 1.0.0. Документация в репозитории — источник истины.

## Принципы
- Safety first: scan и preview до удаления.
- User control: никаких скрытых изменений.
- Least privilege: UI без elevation; права выдаются только конкретной операции.
- Local-first: данные локальные, telemetry не включена по умолчанию.
- Documented development: решения, требования, тесты и релизные отчёты хранятся здесь.
- Verified functionality: функция готова только после реализации, тестов и актуализации документации.

## Технологии
C# / .NET 10 LTS, WPF + MVVM, modular monolith, SQLite, Windows APIs, GitHub Actions.

## Документация
- [Видение продукта](docs/product/PRODUCT_VISION.md)
- [Объём 1.0.0](docs/product/RELEASE_1.0.0_SCOPE.md)
- [Архитектура](docs/architecture/SYSTEM_OVERVIEW.md)
- [Структура репозитория](docs/architecture/REPOSITORY_STRUCTURE.md)
- [Модель безопасности](docs/architecture/SECURITY_MODEL.md)
- [ADR](docs/architecture/ADR/README.md)
- [Git workflow](docs/development/WORKFLOW.md)
- [Политика документации](docs/development/DOCUMENTATION_POLICY.md)
- [Тестовая стратегия](docs/quality/TEST_STRATEGY.md)
- [Инженерные референсы](docs/research/ENGINEERING_REFERENCES.md)
- [Политика технического исследования](docs/research/RESEARCH_POLICY.md)
- [Дизайн-система](docs/design/DESIGN_SYSTEM.md)
- [Политика сторонних ассетов](docs/design/ASSET_POLICY.md)
- [Реестр ассетов](docs/design/ASSET_REGISTER.md)
- [Roadmap](docs/roadmap/ROADMAP.md)

Референсы UX: CCleaner, Advanced SystemCare и другие утилиты. Изучаем сценарии и удобство, не копируем код, графику, тексты или брендинг. Не реализованные функции не описываем как доступные.

Лицензия пока не выбрана. Не копировать защищённые материалы сторонних продуктов.
