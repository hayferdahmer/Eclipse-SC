# Документация Eclipse SC

Эта папка — нормативная документация проекта. Если код и документ расходятся, это дефект: фактическое поведение выясняется, код и документ синхронизируются в одном изменении.

- product/ — назначение, сценарии, требования и границы релизов. Каталог кандидатов очистки: [CLEANUP_CATEGORY_CATALOG.md](product/CLEANUP_CATEGORY_CATALOG.md).
- Коммерческая модель и программа лояльности: [спецификация подписок и лицензирования](product/SUBSCRIPTION_AND_LICENSING_SPECIFICATION.md).
- architecture/ — архитектура, границы модулей, потоки данных и ADR.
- security/ — модели угроз и security review. Cleaner: [CLEANER_THREAT_MODEL.md](security/CLEANER_THREAT_MODEL.md).
- development/ — Git, стандарты кода и правила документации.
- design/ — дизайн-система, ассеты и лицензии.
- research/ — инженерные референсы и политика технического исследования. Коммерческий рынок: [исследование подписок и цен](research/SUBSCRIPTION_MARKET_RESEARCH.md).
- quality/ — тестовая стратегия и verification reports. Cleaner harness: [CLEANER_WINDOWS_HARNESS_SPEC.md](quality/CLEANER_WINDOWS_HARNESS_SPEC.md); design review: [CLEANER_DESIGN_REVIEW.md](quality/CLEANER_DESIGN_REVIEW.md).
- roadmap/ — этапы и состояние работ; [политика версий и план релизов](roadmap/VERSIONING_AND_RELEASE_ROADMAP.md).
- Release readiness: [аудит готовности 1.0.0](quality/RELEASE_READINESS_AUDIT_1.0.0.md).
- releases/ — материалы конкретных релизов.

Статусы должны различать Planned, In progress, Verified, Released, Deferred и Rejected. Исторические release notes не переписываются задним числом.

**Важно:** наличие источника в research не является разрешением на реализацию. Для конкретной функции обязательны спецификация, анализ рисков, проверка применимости к целевым Windows/.NET и тестовые доказательства. Коммерческая спецификация является предложением и не меняет объём 1.0.0.
