using System.Security;
using EclipseSC.Application.Startup;
using EclipseSC.Domain.Startup;
using Microsoft.Win32;

namespace EclipseSC.Infrastructure.Windows.Startup;

public sealed class WindowsStartupInventoryProvider : IStartupInventoryProvider
{
    private const string RunSubKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public Task<StartupInventorySnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException("Startup inventory is supported only on Windows.");
        }

        var entries = new List<StartupEntry>();
        var warnings = new List<string>();
        var views = GetSupportedViews();

        ReadHive(RegistryHive.CurrentUser, StartupEntryScope.CurrentUser, views, entries, warnings, cancellationToken);
        ReadHive(RegistryHive.LocalMachine, StartupEntryScope.AllUsers, views, entries, warnings, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        var snapshot = new StartupInventorySnapshot(entries, warnings, DateTimeOffset.UtcNow);
        return Task.FromResult(snapshot);
    }

    private static IReadOnlyList<(RegistryView View, StartupRegistryView Display)> GetSupportedViews()
    {
        if (!Environment.Is64BitOperatingSystem)
        {
            return [(RegistryView.Default, StartupRegistryView.Native)];
        }

        return
        [
            (RegistryView.Registry64, StartupRegistryView.Registry64),
            (RegistryView.Registry32, StartupRegistryView.Registry32)
        ];
    }

    private static void ReadHive(
        RegistryHive hive,
        StartupEntryScope scope,
        IReadOnlyList<(RegistryView View, StartupRegistryView Display)> views,
        ICollection<StartupEntry> entries,
        ICollection<string> warnings,
        CancellationToken cancellationToken)
    {
        foreach (var (view, displayView) in views)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(hive, view);
                using var runKey = baseKey.OpenSubKey(RunSubKey, writable: false);
                if (runKey is null)
                {
                    continue;
                }

                foreach (var valueName in runKey.GetValueNames())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ReadValue(runKey, hive, scope, displayView, valueName, entries, warnings);
                }
            }
            catch (Exception exception) when (IsExpectedRegistryException(exception))
            {
                warnings.Add($"Не удалось прочитать {hive} ({displayView}): {exception.GetType().Name}.");
            }
        }
    }

    private static void ReadValue(
        RegistryKey runKey,
        RegistryHive hive,
        StartupEntryScope scope,
        StartupRegistryView displayView,
        string valueName,
        ICollection<StartupEntry> entries,
        ICollection<string> warnings)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(valueName))
            {
                warnings.Add("Обнаружена запись с пустым именем; она пропущена.");
                return;
            }

            var value = runKey.GetValue(
                valueName,
                null,
                RegistryValueOptions.DoNotExpandEnvironmentNames);

            if (value is not string command || string.IsNullOrWhiteSpace(command))
            {
                warnings.Add($"Запись автозагрузки «{valueName}» пропущена: неподдерживаемый или пустой тип данных.");
                return;
            }

            var hiveName = hive == RegistryHive.CurrentUser ? "HKEY_CURRENT_USER" : "HKEY_LOCAL_MACHINE";
            var source = $@"{hiveName}\{RunSubKey}";
            var id = $"{hiveName}|{displayView}|{valueName}";

            entries.Add(new StartupEntry(
                id,
                valueName,
                command,
                source,
                scope,
                displayView,
                StartupEntryState.Unknown));
        }
        catch (Exception exception) when (IsExpectedRegistryException(exception))
        {
            warnings.Add($"Не удалось прочитать запись автозагрузки «{valueName}»: {exception.GetType().Name}.");
        }
    }

    private static bool IsExpectedRegistryException(Exception exception) =>
        exception is UnauthorizedAccessException
            or SecurityException
            or IOException
            or ObjectDisposedException;
}
