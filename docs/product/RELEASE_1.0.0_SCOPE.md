# Release scope — 1.0.0

## Цель
Первая самостоятельная версия: надёжная базовая очистка, сводка системы и ограниченное управление автозагрузкой. Никаких обещаний «магического ускорения».

## Must have
**Application shell:** WPF shell, навигация, Eclipse SC theme, состояния загрузки/ошибки, DPI scaling, базовая клавиатурная доступность, локальные настройки и логи.

**System overview:** ОС/версия/архитектура; CPU model/load; RAM total/used/available; диски total/free. Без постоянного elevation.

**Cleaner:** read-only scan разрешённых категорий временных файлов; стартовая категория — временные файлы текущего пользователя. Preview с категорией, путём, размером и объяснением. Явное подтверждение. Повторная проверка каждого кандидата перед удалением. Защита от reparse points, traversal, исключений, locked files и TOCTOU. Skip с причиной и per-item отчёт.

**Startup:** инвентаризация только документированных источников; отображение имени, пути/издателя, источника и состояния. Изменение только поддерживаемых типов записей с подтверждением, backup и проверкой восстановления. Не отключать службы, драйверы, системные/защитные задачи и неизвестные записи.

**Settings/delivery:** настройки исключений, локальная история без содержимого файлов, диагностический экспорт с preview и маскированием путей, CI и installer validation. Подпись обязательна для публичного production-релиза; неподписанный артефакт нельзя называть подписанным.

## Out of scope
Registry cleaner/repair; WinSxS, Installer cache, DriverStore, Prefetch, restore points; Downloads/Documents/Desktop и игровые сохранения; cookies/passwords/sessions; RAM optimizer; изменение pagefile, power plans, Defender, firewall, UAC, драйверов, BCD; игровой режим/FPS booster; аккаунты, реклама и telemetry by default.

## Definition of Done
Нет открытых Critical/High дефектов безопасности или потери данных; CI green; cleaner проверен на locked files, junction/reparse points, Unicode/длинных путях, race conditions и access denied; startup rollback проверен; установка/обновление/удаление проверены; документация и verification report синхронизированы.
