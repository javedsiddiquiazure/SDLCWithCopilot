using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly IssueTrackerDbContext _context;

    public ProjectRepository(IssueTrackerDbContext context) => _context = context;

    public Task AddAsync(Project project, CancellationToken cancellationToken)
    {
        _context.Projects.Add(project);
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => await _context.Projects.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IEnumerable<Project>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken) => await _context.Projects.AsNoTracking().Where(x => x.TenantId == tenantId).ToListAsync(cancellationToken);
}
