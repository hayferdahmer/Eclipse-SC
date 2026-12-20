# System architecture

## Стиль

Windows desktop modular monolith с Clean Architecture-подобными зависимостями и feature-oriented организацией кода. Один продукт и installer; без микросервисов и облачного backend в 1.0.0.

Зависимости направлены внутрь: Domain не зависит от Windows/WPF/SQLite; Application зависит от Domain и собственных абстракций; Infrastructure реализует порты Application; Desktop — composition root и UI. Привилегированный broker не входит в текущий skeleton и не планируется для 1.0.0; он может рассматриваться только для конкретной операции, если будет доказана необходимость elevation.

## Технологии

C# / .NET 10 LTS; WPF + MVVM; SQLite только после утверждения требований persistence; Microsoft.Extensions.Hosting/DI/Logging — только после выбора и проверки конкретных зависимостей; Windows APIs через Infrastructure; GitHub Actions. WPF — зрелый Windows-only framework с XAML и data binding. WebView2 не обязателен для 1.0.0: добавлять только при конкретной UI-задаче. См. https://learn.microsoft.com/dotnet/desktop/wpf/introduction-to-wpf

Windows 11 x64 — основной клиент 1.0.0. Windows 10 не заявлять без отдельной проверки конкретной редакции/канала в актуальной матрице .NET 10. См. https://learn.microsoft.com/dotnet/core/install/windows

## Проекты solution

- EclipseSC.Desktop — WPF executable: Views, ViewModels, navigation, themes, DI composition; без бизнес-логики и прямых OS mutations.
- EclipseSC.Domain — платформонезависимые модели и правила только для реально включённых функций.
- EclipseSC.Application — use cases и порты для system overview, startup inventory/approved startup operations, settings, activity and diagnostics.
- EclipseSC.Infrastructure.Windows — Windows adapters для system information, performance и отдельно поддерживаемых startup sources.
- EclipseSC.Infrastructure.Persistence — локальные настройки/история и миграции, только после утверждения persistence requirements.
- EclipseSC.Contracts — версионированные DTO/enum для IPC только если появится отдельно утверждённая IPC boundary.
- EclipseSC.PrivilegedBroker — не включён в текущий solution; возможен только как отдельное будущее решение, не как обязательная часть 1.0.0.

## First implemented vertical slice

The WPF Shell + Dashboard slice introduces the first read-only system overview path: Desktop composition root and MVVM dashboard → Application `GetSystemOverview` use case and `ISystemOverviewProvider` port → Windows adapter using Windows APIs and read-only system queries → immutable Domain snapshot. CPU utilization is sampled over a short interval; physical memory and fixed local drives are queried without elevation. A provider failure is surfaced as an error state rather than replaced with invented data. The implementation is an initial vertical slice, not a complete 1.0.0 feature set.

## Feature areas

1.0.0: Application shell, SystemOverview, read-only Monitoring, Startup inventory/ограниченные проверенные изменения, Settings, Activity, Diagnostics.

Post-1.0.0 only: Cleaner, destructive filesystem operations, privileged broker unless separately justified. Не создавать общий Utils/Common проект без доказанной общей ответственности.

## Future Cleaner architecture (not in 1.0.0)

Если Cleaner будет отдельно одобрен после 1.0.0, возможные use cases могут включать ScanCleanup, PreviewCleanup и ExecuteCleanup. Они не являются текущими требованиями или реализованными интерфейсами. До отдельного approval запрещены production deletion services, cleanup UI и destructive filesystem operations.

Любая будущая реализация должна пройти утверждённый каталог категорий, threat model, изолированный harness, same-object mutation proof и Windows 11 VM verification. Если безопасность не доказана — skip, без path-based fallback.

## Data

Установка в Program Files. Настройки, SQLite (если будет добавлена), логи и данные приложения — в профиле пользователя, LocalAppData/EclipseSC. Не хранить содержимое пользовательских файлов, пароли, cookies, tokens или документы. Экспорт отчётов маскирует чувствительные пути по умолчанию.

## Надёжность

Сбор системных данных async/cancellable с ограничением параллелизма; UI thread не блокируется; ошибки IO/IPC изолируются; недоступные метрики явно обозначаются; частичная ошибка не становится ложным успехом.
