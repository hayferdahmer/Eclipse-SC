# Security model

## Угрозы

Случайное удаление личных/системных данных; path traversal и reparse-point обходы; TOCTOU; злоупотребление elevation/IPC; повреждение автозагрузки; подмена обновления; утечка путей/диагностики.

Подробная модель угроз Cleaner, включая активы, границы доверия, сценарии TM-01–TM-14 и review gates, находится в [CLEANER_THREAT_MODEL.md](../security/CLEANER_THREAT_MODEL.md). Этот документ остаётся общей политикой безопасности проекта.

## Least privilege

Desktop работает без elevation. Отдельная операция, если требует прав, объясняет причину и использует минимальный broker. Не запускать всё приложение администратором. Постоянная Windows-служба не входит в 1.0.0.

## Cleaner safety

- Scan всегда read-only; удаляются только документированные allowlisted категории.
- Не следовать по symlink/junction/reparse points.
- Канонизировать путь и проверять разрешённый корень.
- Повторно проверять объект непосредственно перед удалением; учитывать TOCTOU.
- Не удалять рекурсивно непроверенное содержимое; не использовать cmd/PowerShell/wildcard shell deletion.
- При сомнении — skip, а не elevated retry.
- Системные каталоги и пользовательские документы запрещены без отдельного ADR и явного UX.

## Broker IPC

Named pipe с ограничивающим ACL; проверка Windows identity клиента; версия протокола; лимит размера, timeout, cancellation; типизированные DTO; allowlist операций. Не принимать произвольные executable paths, command lines, scripts или registry paths. PID/имя процесса сами по себе не подтверждают подлинность. Документация: https://learn.microsoft.com/windows/apps/develop/communication/interprocess-communication

## Startup

Только явно поддержанные источники и типы. Снимок исходного значения до изменения. Восстановление и проверка результата. Не отключать службы, драйверы, защитные или системные задачи, неизвестные записи.

## Privacy and supply chain

Local-first; telemetry off by default. Не собирать имена/содержимое файлов для аналитики. Не хранить credentials, passwords, cookies, sessions или tokens. Логи ограничены; экспорт маскирует пути. Публичный production-релиз требует проверки подписи пакета и происхождения; неподписанный артефакт честно помечается.

Любая операция с файлами, реестром, автозагрузкой, правами, службами или elevated code требует feature spec, threat review, negative tests, rollback tests и security review до merge.
