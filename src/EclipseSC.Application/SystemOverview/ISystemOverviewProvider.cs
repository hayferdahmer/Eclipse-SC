using EclipseSC.Domain.SystemOverview;

namespace EclipseSC.Application.SystemOverview;

public interface ISystemOverviewProvider
{
    Task<SystemOverviewSnapshot> GetSnapshotAsync(CancellationToken cancellationToken);
}
