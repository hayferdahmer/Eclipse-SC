# System architecture

## Стиль
Windows desktop modular monolith с Clean Architecture-подобными зависимостями и feature-oriented организацией кода. Один продукт и installer; без микросервисов и облачного backend в 1.0.0.

Зависимости направлены внутрь: Domain не зависит от Windows/WPF/SQLite; Application зависит от Domain и собственных абстракций; Infrastructure реализует порты Application; Desktop — composition root и UI; Privileged Broker — отдельная минимальная граница для конкретных административных операций.

## Технологии
C# / .NET 10 LTS; WPF + MVVM; SQLite; Microsoft.Extensions.Hosting/DI/Logging; Windows APIs через Infrastructure; GitHub Actions. WPF — зрелый Windows-only framework с XAML и data binding. WebView2 не обязателен для 1.0.0: добавлять только при конкретной UI-задаче. См. https://learn.microsoft.com/dotnet/desktop/wpf/introduction-to-wpf

Windows 11 — основной клиент. Windows 10 поддерживается только в редакциях/каналах, входящих в актуальную матрицу .NET 10; это проверяется на CI. Не обещать поддержку Windows 10 Home/Pro после EOS. См. https://learn.microsoft.com/dotnet/core/install/windows

## Проекты solution
- EclipseSC.Desktop — WPF executable: Views, ViewModels, navigation, themes, DI composition; без бизнес-логики очистки и прямых OS mutations.
- EclipseSC.Domain — CleanupCandidate, CleanupPlan, CleanupResult, StartupEntry, SystemSnapshot, safety policies.
- EclipseSC.Application — use cases и порты: ScanCleanup, PreviewCleanup, ExecuteCleanup, GetSystemOverview, EnumerateStartupEntries, ChangeStartupEntry, GetOperationHistory, ExportDiagnosticReport.
- EclipseSC.Infrastructure.Windows — файловая система, безопасное перечисление, system info, performance, startup, sensors.
- EclipseSC.Infrastructure.Persistence — SQLite, repositories, versioned migrations, retention.
- EclipseSC.Contracts — версионированные DTO/enum для IPC.
- EclipseSC.PrivilegedBroker — минимальный UAC-launched процесс с named pipe, allowlist и ограниченными handlers; не служба.

## Feature areas
SystemOverview, Cleanup, Startup, Monitoring, Settings, Activity, Diagnostics. Не создавать общий Utils/Common проект без доказанной общей ответственности.

## Потоки
Scan: UI → Application → Cleanup policy → filesystem adapter → read-only candidates → preview.
Cleanup: подтверждение → повторная валидация → проверка пути/типа/исключений → удаление разрешённых объектов → per-item result → history.
Privileged action: объяснение UAC → запуск broker → ACL-protected IPC → identity/protocol/allowlist validation → одна операция → результат → завершение процесса.

## Данные
Установка в Program Files. Настройки, SQLite, логи и данные приложения — в профиле пользователя, LocalAppData/EclipseSC. Не хранить содержимое удалённых файлов, пароли, cookies, tokens или документы. Экспорт отчётов маскирует чувствительные пути по умолчанию.

## Надёжность
Сканирование async/cancellable с ограничением параллелизма; UI thread не блокируется; полный диск не сканируется без выбора; ошибки IO/IPC изолируются; частичная ошибка не становится ложным успехом.
