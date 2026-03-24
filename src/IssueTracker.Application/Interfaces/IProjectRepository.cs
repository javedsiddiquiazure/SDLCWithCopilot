using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Interfaces;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Project>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken);
    Task AddAsync(Project project, CancellationToken cancellationToken);
}
