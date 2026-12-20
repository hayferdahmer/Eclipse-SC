# Documentation policy

## Source of truth
Вся долговременная информация проекта хранится в репозитории. История чата не является спецификацией. Разработчик должен суметь продолжить работу, опираясь на GitHub.

## Где хранить
README — обзор; product — назначение, сценарии и scope; architecture — система, границы, потоки, данные и ADR; development — workflow и coding standards; quality — тесты и verification reports; roadmap — состояние; releases — материалы версий.

## Обновление вместе с кодом
Новая функция: feature spec, roadmap/scope, tests. Изменение поведения: spec, tests, changelog. Новая зависимость/платформа: ADR. Привилегированная операция: security model, threat analysis, tests. Схема данных: data model, migration notes, upgrade tests. CI/release: workflow docs. Публичный релиз: changelog, release notes, verification report и version metadata.

## Качество
Русский для продуктовых/архитектурных объяснений; английский для identifiers/API/commit subjects. Статус работы явный. Даты ISO 8601. Не дублировать большие блоки — использовать ссылки. Acceptance criteria должны быть проверяемыми. Не записывать credentials, keys, личные данные и сырые diagnostic dumps.

## Handoff
После каждого milestone обновить roadmap и verification report: commit SHA, scope, точные команды/результаты тестов, дефекты/блокеры, следующий ограниченный шаг и запреты на scope.

Документация проходит review как код: ссылки, пути, версии, статусы, примеры и диаграммы должны совпадать с репозиторием. Пропущенный тест не считается пройденным.
