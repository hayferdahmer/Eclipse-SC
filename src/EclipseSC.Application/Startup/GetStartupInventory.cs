using EclipseSC.Domain.Startup;

namespace EclipseSC.Application.Startup;

public sealed class GetStartupInventory(IStartupInventoryProvider provider)
{
    public Task<StartupInventorySnapshot> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return provider.GetSnapshotAsync(cancellationToken);
    }
}
