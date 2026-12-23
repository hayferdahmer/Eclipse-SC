# Документация Eclipse SC

Эта папка содержит нормативные продуктовые, архитектурные, security, design и quality документы. Код и документация должны описывать одно и то же состояние; расхождение считается дефектом.

- `product/` — продукт, требования и границы релизов. [Release 1.0.0](product/RELEASE_1.0.0_SCOPE.md), [Product Vision](product/PRODUCT_VISION.md), [Cleaner category catalog](product/CLEANUP_CATEGORY_CATALOG.md).
- `architecture/` — архитектура Tauri/Rust, структура репозитория, границы IPC, безопасность и ADR.
- `security/` — модели угроз. Cleaner threat model относится только к возможному будущему Cleaner и не разрешает его реализацию.
- `development/` — workflow и политика документации.
- `design/` — дизайн-система, политика ассетов и реестр лицензий.
- `quality/` — стратегия тестирования, проверки и исторические verification reports.
- `research/` — инженерные источники и политика исследования.
- `roadmap/` — последовательность работ и актуальные статусы.

## Правила статусов

Использовать Planned, In progress, Verified, Released, Deferred и Rejected. Не помечать запланированную функцию как реализованную. Исторические отчёты и решения не переписываются так, чтобы менять факты прошлого; изменившееся решение фиксируется новым ADR.

## Технологическая актуальность

Активная целевая платформа: Tauri 2 + Rust + React/TypeScript. WPF/.NET материалы в `archive/wpf-prototype/` — исторический прототип. Старые .NET ADR сохраняются со статусом Superseded. Новая архитектура и структура описаны в [SYSTEM_OVERVIEW.md](architecture/SYSTEM_OVERVIEW.md) и [REPOSITORY_STRUCTURE.md](architecture/REPOSITORY_STRUCTURE.md).

Коммерческая спецификация подписок и исследования рынка остаются будущими документами. Они не меняют функциональный scope 1.0.0 и не означают, что аккаунты, платежи или лицензирование реализованы.
