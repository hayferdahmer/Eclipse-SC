using System.Collections.ObjectModel;
using EclipseSC.Application.Startup;
using EclipseSC.Desktop.Infrastructure;
using EclipseSC.Domain.Startup;

namespace EclipseSC.Desktop.ViewModels;

public sealed class StartupManagerViewModel : ObservableObject, IDisposable
{
    private readonly GetStartupInventory _getStartupInventory;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _isBusy;
    private bool _isDisposed;
    private string _status = "Готово к просмотру автозагрузки";
    private string _lastUpdated = "Ещё не обновлялось";
    private string? _errorMessage;

    public StartupManagerViewModel(GetStartupInventory getStartupInventory)
    {
        _getStartupInventory = getStartupInventory;
        RefreshCommand = new AsyncRelayCommand(LoadAsync, () => !IsBusy);
    }

    public AsyncRelayCommand RefreshCommand { get; }
    public ObservableCollection<StartupEntryViewModel> Entries { get; } = [];
    public ObservableCollection<string> Warnings { get; } = [];

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RefreshCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string Status { get => _status; private set => SetProperty(ref _status, value); }
    public string LastUpdated { get => _lastUpdated; private set => SetProperty(ref _lastUpdated, value); }
    public string? ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }

    public async Task LoadAsync()
    {
        if (IsBusy || _isDisposed)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        Status = "Читаем поддерживаемые источники автозагрузки…";

        try
        {
            var snapshot = await Task.Run(
                () => _getStartupInventory.ExecuteAsync(_lifetime.Token),
                _lifetime.Token);
            Entries.Clear();
            foreach (var entry in snapshot.Entries.OrderBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase))
            {
                Entries.Add(new StartupEntryViewModel(entry));
            }

            Warnings.Clear();
            foreach (var warning in snapshot.Warnings)
            {
                Warnings.Add(warning);
            }

            Status = $"Найдено записей: {Entries.Count}";
            LastUpdated = $"Обновлено: {snapshot.CapturedAt.ToLocalTime():HH:mm:ss}";
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested)
        {
            Status = "Чтение остановлено";
        }
        catch (Exception exception)
        {
            ErrorMessage = "Не удалось прочитать источники автозагрузки. Системные данные не изменялись.";
            Status = "Ошибка чтения";
            System.Diagnostics.Trace.TraceError(exception.ToString());
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}

public sealed class StartupEntryViewModel(StartupEntry entry)
{
    public string Name { get; } = entry.Name;
    public string Command { get; } = entry.Command;
    public string Scope { get; } = entry.Scope == StartupEntryScope.CurrentUser ? "Текущий пользователь" : "Все пользователи";
    public string State { get; } = entry.State switch
    {
        StartupEntryState.Unknown => "Не определено",
        _ => "Неизвестно"
    };
    public string RegistryView { get; } = entry.RegistryView switch
    {
        StartupRegistryView.Registry32 => "32-bit",
        StartupRegistryView.Registry64 => "64-bit",
        _ => "Системное представление"
    };
    public string Source { get; } = entry.Source;
}
