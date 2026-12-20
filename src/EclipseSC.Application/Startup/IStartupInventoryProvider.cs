using EclipseSC.Domain.Startup;

namespace EclipseSC.Application.Startup;

public interface IStartupInventoryProvider
{
    Task<StartupInventorySnapshot> GetSnapshotAsync(CancellationToken cancellationToken);
}
