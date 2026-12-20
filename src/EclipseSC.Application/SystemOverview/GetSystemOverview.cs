using EclipseSC.Domain.SystemOverview;

namespace EclipseSC.Application.SystemOverview;

public sealed class GetSystemOverview(ISystemOverviewProvider provider)
{
    public Task<SystemOverviewSnapshot> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);
        cancellationToken.ThrowIfCancellationRequested();

        return provider.GetSnapshotAsync(cancellationToken);
    }
}
