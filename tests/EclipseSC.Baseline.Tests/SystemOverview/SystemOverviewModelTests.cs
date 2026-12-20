using EclipseSC.Domain.SystemOverview;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EclipseSC.Baseline.Tests.SystemOverview;

[TestClass]
public sealed class SystemOverviewModelTests
{
    [TestMethod]
    public void MemoryInfoCalculatesUsedBytesAndPercentage()
    {
        var memory = new MemoryInfo(16_000, 4_000);

        Assert.AreEqual(12_000UL, memory.UsedBytes);
        Assert.AreEqual(75d, memory.UsagePercent, 0.001);
    }

    [TestMethod]
    public void MemoryInfoZeroTotalProducesZeroPercentage()
    {
        var memory = new MemoryInfo(0, 0);

        Assert.AreEqual(0d, memory.UsagePercent);
    }

    [TestMethod]
    public void DriveInfoSnapshotClampsInconsistentAvailableSpace()
    {
        var drive = new DriveInfoSnapshot("X:\\", "NTFS", 100, 150);

        Assert.AreEqual(0UL, drive.UsedBytes);
        Assert.AreEqual(0d, drive.UsagePercent);
    }
}
