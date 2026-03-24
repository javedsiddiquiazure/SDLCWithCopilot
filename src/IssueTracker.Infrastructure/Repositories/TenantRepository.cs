using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly IssueTrackerDbContext _context;

    public TenantRepository(IssueTrackerDbContext context) => _context = context;

    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        _context.Tenants.Add(tenant);
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Tenant>> GetAllAsync(CancellationToken cancellationToken) => await _context.Tenants.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => await _context.Tenants.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
