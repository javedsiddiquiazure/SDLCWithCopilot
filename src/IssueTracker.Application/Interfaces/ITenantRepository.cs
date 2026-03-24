using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Interfaces;

public interface ITenantRepository
{
    Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Tenant>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
}
