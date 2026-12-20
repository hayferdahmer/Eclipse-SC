namespace EclipseSC.Domain.SystemOverview;

public sealed record SystemOverviewSnapshot(
    OperatingSystemInfo OperatingSystem,
    ProcessorInfo Processor,
    MemoryInfo Memory,
    IReadOnlyList<DriveInfoSnapshot> Drives,
    DateTimeOffset CapturedAt);

public sealed record OperatingSystemInfo(
    string Name,
    string Version,
    string Architecture);

public sealed record ProcessorInfo(
    string Name,
    int LogicalProcessorCount,
    double UsagePercent);

public sealed record MemoryInfo(
    ulong TotalBytes,
    ulong AvailableBytes)
{
    public ulong UsedBytes => TotalBytes >= AvailableBytes
        ? TotalBytes - AvailableBytes
        : 0;

    public double UsagePercent => TotalBytes == 0
        ? 0
        : Math.Clamp(UsedBytes * 100d / TotalBytes, 0, 100);
}

public sealed record DriveInfoSnapshot(
    string Name,
    string Format,
    ulong TotalBytes,
    ulong AvailableBytes)
{
    public ulong UsedBytes => TotalBytes >= AvailableBytes
        ? TotalBytes - AvailableBytes
        : 0;

    public double UsagePercent => TotalBytes == 0
        ? 0
        : Math.Clamp(UsedBytes * 100d / TotalBytes, 0, 100);
}
