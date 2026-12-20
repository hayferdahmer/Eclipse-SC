using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using EclipseSC.Application.SystemOverview;
using EclipseSC.Domain.SystemOverview;

namespace EclipseSC.Infrastructure.Windows.SystemOverview;

public sealed class WindowsSystemOverviewProvider : ISystemOverviewProvider
{
    private const int CpuSampleIntervalMilliseconds = 350;

    public async Task<SystemOverviewSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var processorName = ReadProcessorName();
        var processorCount = Environment.ProcessorCount;
        var cpuUsage = await ReadCpuUsageAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();

        var memory = ReadMemory();
        var drives = ReadDrives(cancellationToken);

        var os = new OperatingSystemInfo(
            GetWindowsName(),
            Environment.OSVersion.Version.ToString(),
            RuntimeInformation.OSArchitecture.ToString());

        return new SystemOverviewSnapshot(
            os,
            new ProcessorInfo(processorName, processorCount, cpuUsage),
            memory,
            drives,
            DateTimeOffset.UtcNow);
    }

    private static string ReadProcessorName()
    {
        try
        {
            return Registry.GetValue(
                @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0",
                "ProcessorNameString",
                null) as string ?? "Недоступно";
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or System.Security.SecurityException)
        {
            return "Недоступно";
        }
    }

    private static string GetWindowsName()
    {
        if (!OperatingSystem.IsWindows())
        {
            return "Неподдерживаемая ОС";
        }

        var build = Environment.OSVersion.Version.Build;
        return build >= 22000 ? "Windows 11" : "Windows";
    }

    private static MemoryInfo ReadMemory()
    {
        var status = new MemoryStatusEx
        {
            Length = (uint)Marshal.SizeOf<MemoryStatusEx>()
        };

        if (!GlobalMemoryStatusEx(ref status))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Не удалось получить сведения о памяти.");
        }

        return new MemoryInfo(status.TotalPhysical, status.AvailablePhysical);
    }

    private static IReadOnlyList<DriveInfoSnapshot> ReadDrives(CancellationToken cancellationToken)
    {
        var result = new List<DriveInfoSnapshot>();

        foreach (var drive in DriveInfo.GetDrives())
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                if (!drive.IsReady || drive.DriveType != DriveType.Fixed)
                {
                    continue;
                }

                result.Add(new DriveInfoSnapshot(
                    drive.Name,
                    drive.DriveFormat,
                    checked((ulong)drive.TotalSize),
                    checked((ulong)drive.AvailableFreeSpace)));
            }
            catch (Exception exception) when (
                exception is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                // A drive that cannot be queried is omitted rather than represented with fabricated values.
            }
        }

        return result;
    }

    private static async Task<double> ReadCpuUsageAsync(CancellationToken cancellationToken)
    {
        if (!GetSystemTimes(out var idleBefore, out var kernelBefore, out var userBefore))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Не удалось получить сведения о загрузке CPU.");
        }

        await Task.Delay(CpuSampleIntervalMilliseconds, cancellationToken).ConfigureAwait(false);

        if (!GetSystemTimes(out var idleAfter, out var kernelAfter, out var userAfter))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Не удалось получить сведения о загрузке CPU.");
        }

        var idleDelta = ToUInt64(idleAfter) - ToUInt64(idleBefore);
        var totalBefore = ToUInt64(kernelBefore) + ToUInt64(userBefore);
        var totalAfter = ToUInt64(kernelAfter) + ToUInt64(userAfter);
        var totalDelta = totalAfter - totalBefore;

        if (totalDelta == 0 || totalDelta < idleDelta)
        {
            return 0;
        }

        return Math.Clamp((totalDelta - idleDelta) * 100d / totalDelta, 0, 100);
    }

    private static ulong ToUInt64(System.Runtime.InteropServices.ComTypes.FILETIME value) =>
        ((ulong)value.dwHighDateTime << 32) | value.dwLowDateTime;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemTimes(
        out System.Runtime.InteropServices.ComTypes.FILETIME idleTime,
        out System.Runtime.InteropServices.ComTypes.FILETIME kernelTime,
        out System.Runtime.InteropServices.ComTypes.FILETIME userTime);
}
