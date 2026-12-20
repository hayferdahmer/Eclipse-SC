# Development workflow

## Branch model
- main — единственная постоянная ветка и источник истины.
- Начальный фундамент 1.0.0 создаётся в main.
- Для последующих feature/fix/version updates создаются короткоживущие ветки от актуального main.
- Имена: feat/<scope>, fix/<scope>, docs/<scope>, test/<scope>; release/<version> — только при необходимости стабилизации релиза.
- Постоянных develop/dev веток нет.
- Изменения возвращаются в main через PR после CI и review. После merge временная ветка удаляется.
- Не force-push main и не переписывать опубликованную историю.

## Последовательность
1. Прочитать README, roadmap, feature spec и связанные ADR.
2. Определить scope, риски, зависимости и acceptance criteria.
3. Для нетривиальной функции создать/обновить spec до реализации.
4. Реализовать законченный vertical slice.
5. Добавить тесты и negative paths.
6. Обновить документацию и changelog в том же изменении.
7. Запустить format check, analyzers, build и релевантные тесты.
8. Проверить diff на секреты, generated files и scope creep.
9. Открыть PR с summary, test evidence, рисками и ссылками на docs.
10. Merge только после прохождения обязательных проверок.

## CI baseline
The Windows workflow currently performs:
- Restore using the pinned .NET 10 SDK policy (global.json with feature-band roll-forward).
- dotnet format verification; it must never rewrite or commit files.
- Release build of the full solution.
- Baseline MSTest execution and TRX artifact upload.

A green baseline pipeline proves only that the current skeleton builds and its runtime baseline tests pass. It does not certify Windows 11 compatibility or any unimplemented product feature. Add feature-specific tests with each vertical slice.

## Commits
Conventional Commits: feat(cleaner): ..., fix(startup): ..., docs(architecture): ..., test(cleaner): ..., chore(ci): ... . Коммиты сфокусированные; форматирование не смешивать с логикой.

## Pull Request gates
CI green; нет новых Critical/High security issues; тесты покрывают позитивные и негативные сценарии; docs/changelog актуальны; нет незаявленных зависимостей; системные изменения имеют rollback evidence.

## Versioning
Semantic Versioning: 1.0.0 — первый стабильный релиз; 1.0.x — совместимые исправления; 1.x.0 — совместимые функции; 2.0.0 — breaking changes.

Защиту main и required checks включить в GitHub settings, если доступно. Если настройки нельзя применить через подключение, зафиксировать ограничение, а не заявлять, что защита включена.
