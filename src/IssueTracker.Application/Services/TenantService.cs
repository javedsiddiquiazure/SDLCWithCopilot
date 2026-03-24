using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Services;

public class TenantService
{
    private readonly ITenantRepository _tenantRepository;

    public TenantService(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public Task<IEnumerable<Tenant>> GetAllAsync(CancellationToken cancellationToken) => _tenantRepository.GetAllAsync(cancellationToken);

    public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => _tenantRepository.GetByIdAsync(id, cancellationToken);

    public Task CreateAsync(Tenant tenant, CancellationToken cancellationToken) => _tenantRepository.AddAsync(tenant, cancellationToken);
}
