using System.Collections.ObjectModel;
using System.Globalization;
using EclipseSC.Application.SystemOverview;
using EclipseSC.Desktop.Infrastructure;
using EclipseSC.Domain.SystemOverview;

namespace EclipseSC.Desktop.ViewModels;

public sealed class DashboardViewModel : ObservableObject, IDisposable
{
    private readonly GetSystemOverview _getSystemOverview;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _isBusy;
    private bool _isDisposed;
    private string _status = "Готово к получению данных";
    private string? _errorMessage;
    private string _operatingSystem = "Загрузка…";
    private string _processorName = "Загрузка…";
    private string _processorCount = "—";
    private double _cpuUsage;
    private string _memorySummary = "Загрузка…";
    private double _memoryUsage;
    private string _lastUpdated = "Ещё не обновлялось";

    public DashboardViewModel(GetSystemOverview getSystemOverview)
    {
        _getSystemOverview = getSystemOverview;
        RefreshCommand = new AsyncRelayCommand(LoadAsync, () => !IsBusy);
    }

    public AsyncRelayCommand RefreshCommand { get; }

    public ObservableCollection<DriveViewModel> Drives { get; } = [];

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
    public string? ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }
    public string OperatingSystem { get => _operatingSystem; private set => SetProperty(ref _operatingSystem, value); }
    public string ProcessorName { get => _processorName; private set => SetProperty(ref _processorName, value); }
    public string ProcessorCount { get => _processorCount; private set => SetProperty(ref _processorCount, value); }
    public double CpuUsage { get => _cpuUsage; private set => SetProperty(ref _cpuUsage, value); }
    public string CpuUsageText => $"{CpuUsage.ToString("0", CultureInfo.InvariantCulture)}%";
    public string MemorySummary { get => _memorySummary; private set => SetProperty(ref _memorySummary, value); }
    public double MemoryUsage { get => _memoryUsage; private set => SetProperty(ref _memoryUsage, value); }
    public string MemoryUsageText => $"{MemoryUsage.ToString("0", CultureInfo.InvariantCulture)}%";
    public string LastUpdated { get => _lastUpdated; private set => SetProperty(ref _lastUpdated, value); }

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        Status = "Собираем сведения о системе…";

        try
        {
            var snapshot = await _getSystemOverview.ExecuteAsync(_lifetime.Token);
            Apply(snapshot);
            Status = "Сведения обновлены";
        }
        catch (OperationCanceledException) when (_lifetime.IsCancellationRequested)
        {
            Status = "Обновление остановлено";
        }
        catch (Exception exception)
        {
            ErrorMessage = "Не удалось получить сведения о системе. Повторите попытку.";
            Status = "Не удалось обновить данные";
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

    private void Apply(SystemOverviewSnapshot snapshot)
    {
        OperatingSystem = $"{snapshot.OperatingSystem.Name} · {snapshot.OperatingSystem.Version} · {snapshot.OperatingSystem.Architecture}";
        ProcessorName = snapshot.Processor.Name;
        ProcessorCount = $"{snapshot.Processor.LogicalProcessorCount} логических процессоров";
        CpuUsage = Math.Clamp(snapshot.Processor.UsagePercent, 0, 100);
        OnPropertyChanged(nameof(CpuUsageText));

        MemorySummary = $"{FormatBytes(snapshot.Memory.UsedBytes)} использовано из {FormatBytes(snapshot.Memory.TotalBytes)}";
        MemoryUsage = snapshot.Memory.UsagePercent;
        OnPropertyChanged(nameof(MemoryUsageText));

        Drives.Clear();
        foreach (var drive in snapshot.Drives)
        {
            Drives.Add(new DriveViewModel(drive));
        }

        LastUpdated = $"Обновлено: {snapshot.CapturedAt.ToLocalTime():HH:mm:ss}";
    }

    private static string FormatBytes(ulong bytes)
    {
        string[] units = ["Б", "КБ", "МБ", "ГБ", "ТБ"];
        var value = (double)bytes;
        var unit = 0;

        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return $"{value:0.##} {units[unit]}";
    }
}

public sealed class DriveViewModel(DriveInfoSnapshot drive)
{
    public string Name { get; } = drive.Name;
    public string Details { get; } = $"{Format(drive.UsedBytes)} занято из {Format(drive.TotalBytes)} · {drive.Format}";
    public double UsagePercent { get; } = drive.UsagePercent;

    private static string Format(ulong bytes) => $"{bytes / 1024d / 1024 / 1024:0.##} ГБ";
}
