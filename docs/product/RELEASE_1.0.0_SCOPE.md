# Release scope — 1.0.0

Version policy and later candidate milestones: [versioning and release roadmap](../roadmap/VERSIONING_AND_RELEASE_ROADMAP.md).

## Цель

Первая самостоятельная версия Eclipse SC для Windows 11 x64: понятная сводка состояния системы, безопасное ограниченное управление автозагрузкой, локальные настройки и диагностика. Приложение не обещает «магического ускорения» и не удаляет файлы пользователя в версии 1.0.0.

## Must have

**Application shell:** WPF shell, MVVM/navigation, Eclipse SC theme, состояния загрузки/ошибки/пустых данных, DPI scaling, клавиатурная доступность, локальные настройки и ограниченные логи.

**System overview:** ОС/версия/архитектура; CPU model/load; RAM total/used/available; диски total/free. Только read-only сбор данных, без постоянного elevation. Недоступные метрики явно обозначаются как unavailable, не подменяются вымышленными значениями.

**Startup:** инвентаризация только документированных и явно поддерживаемых источников; отображение имени, пути/издателя, источника и состояния. Изменение — только для отдельно allowlisted типов записей, с подтверждением, сохранением исходного состояния, rollback и post-change verification. Не отключать службы, драйверы, системные/защитные задачи и неизвестные записи. Если восстановление не доказано, изменение такого типа не включать.

**Settings/diagnostics:** локальные пользовательские настройки; privacy controls; bounded local logs; диагностический экспорт с предварительным просмотром и маскированием персональных путей. История содержит только факты реально выполненных операций, без содержимого пользовательских файлов.

**Delivery:** CI, воспроизводимая Release-сборка, установка/обновление/удаление, проверка подписи и контрольных сумм. Подпись обязательна для публичного production-релиза; неподписанный артефакт нельзя называть подписанным.

## Explicitly out of scope for 1.0.0

**Cleaner / deletion:** удаление временных файлов пользователя, third-party application caches, app-owned transient data и любые другие файловые cleanup-операции. CAND-01 (current user's temporary directory) имеет статус Deferred и не входит в 1.0.0. CAND-02 не реализуется: Eclipse SC не создаёт для Cleaner отдельный cache/workspace. CAND-03 отклонена для 1.0.0. В интерфейсе нельзя показывать фиктивное сканирование, обещание освобождённого места или неработающую очистку как доступную функцию.

Также исключены:
- Registry cleaner/repair.
- WinSxS, Windows Installer cache, DriverStore, Prefetch, restore points, Windows Update/servicing data.
- Downloads, Desktop, Documents, Pictures, Videos, Music, Recycle Bin и игровые сохранения.
- Cookies, passwords, sessions, browser profiles и third-party application data.
- RAM optimizer; изменение pagefile, power plans, Defender, firewall, UAC, драйверов, BCD.
- Игровой режим/FPS booster.
- Аккаунты, реклама и telemetry by default.
- Постоянная Windows Service и системно-привилегированная очистка.

## Cleaner future gate

Возвращение Cleaner после 1.0.0 возможно только отдельным решением: обновлённый каталог категорий, утверждённые threat model и harness, реализованный изолированный тестовый стенд, доказательства на disposable Windows 11 x64 VM и отдельное разрешение на production implementation. Успешный CI документации не является таким разрешением.

## Definition of Done

- Нет открытых Critical/High дефектов безопасности или потери данных.
- Все заявленные функции реализованы и покрыты релевантными unit/integration/UI тестами.
- CI green на точном release commit.
- Startup rollback доказан для каждого включённого изменяемого типа.
- Windows 11 x64 clean-machine verification завершена.
- Установка, первый запуск, обновление и удаление проверены.
- Подпись и SHA-256 проверены для публичного production artifact.
- Документация, changelog, known limitations и verification report синхронизированы.
- Cleaner не входит в релиз и не заявляется как реализованная функция.
