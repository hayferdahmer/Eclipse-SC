using EclipseSC.Application.Startup;
using EclipseSC.Domain.Startup;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EclipseSC.Baseline.Tests.Startup;

[TestClass]
public sealed class GetStartupInventoryTests
{
    [TestMethod]
    public async Task ExecuteAsyncReturnsSnapshotFromProvider()
    {
        var expected = new StartupInventorySnapshot(
            [new StartupEntry(
                "HKEY_CURRENT_USER|Registry64|Example",
                "Example",
                "\"C:\\Apps\\Example.exe\" --background",
                "HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Run",
                StartupEntryScope.CurrentUser,
                StartupRegistryView.Registry64,
                StartupEntryState.Unknown)],
            [],
            DateTimeOffset.UtcNow);
        var provider = new FakeStartupInventoryProvider(expected);
        var useCase = new GetStartupInventory(provider);

        var actual = await useCase.ExecuteAsync();

        Assert.AreSame(expected, actual);
        Assert.AreEqual(StartupEntryState.Unknown, actual.Entries[0].State);
        Assert.AreEqual(1, provider.CallCount);
    }

    [TestMethod]
    public async Task ExecuteAsyncDoesNotCallProviderWhenCanceled()
    {
        var provider = new FakeStartupInventoryProvider(new StartupInventorySnapshot([], [], DateTimeOffset.UtcNow));
        var useCase = new GetStartupInventory(provider);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => useCase.ExecuteAsync(cancellation.Token));

        Assert.AreEqual(0, provider.CallCount);
    }

    private sealed class FakeStartupInventoryProvider(StartupInventorySnapshot snapshot) : IStartupInventoryProvider
    {
        public int CallCount { get; private set; }

        public Task<StartupInventorySnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(snapshot);
        }
    }
}
