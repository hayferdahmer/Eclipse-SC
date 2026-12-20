using EclipseSC.Application.SystemOverview;
using EclipseSC.Domain.SystemOverview;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EclipseSC.Baseline.Tests.SystemOverview;

[TestClass]
public sealed class GetSystemOverviewTests
{
    [TestMethod]
    public async Task ExecuteAsync_ReturnsSnapshotFromProvider()
    {
        var expected = new SystemOverviewSnapshot(
            new OperatingSystemInfo("Windows 11", "10.0.26100", "X64"),
            new ProcessorInfo("Test CPU", 8, 24),
            new MemoryInfo(16_000, 4_000),
            [new DriveInfoSnapshot("C:\\", "NTFS", 1_000, 250)],
            DateTimeOffset.UtcNow);
        var provider = new FakeSystemOverviewProvider(expected);
        var useCase = new GetSystemOverview(provider);

        var actual = await useCase.ExecuteAsync();

        Assert.AreSame(expected, actual);
        Assert.AreEqual(1, provider.CallCount);
    }

    [TestMethod]
    public async Task ExecuteAsync_ThrowsWhenCancellationWasRequested()
    {
        var provider = new FakeSystemOverviewProvider(CreateSnapshot());
        var useCase = new GetSystemOverview(provider);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsExceptionAsync<OperationCanceledException>(
            () => useCase.ExecuteAsync(cancellation.Token));

        Assert.AreEqual(0, provider.CallCount);
    }

    private static SystemOverviewSnapshot CreateSnapshot() => new(
        new OperatingSystemInfo("Windows 11", "10.0.26100", "X64"),
        new ProcessorInfo("Test CPU", 8, 0),
        new MemoryInfo(100, 50),
        [],
        DateTimeOffset.UtcNow);

    private sealed class FakeSystemOverviewProvider(SystemOverviewSnapshot snapshot) : ISystemOverviewProvider
    {
        public int CallCount { get; private set; }

        public Task<SystemOverviewSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(snapshot);
        }
    }
}
