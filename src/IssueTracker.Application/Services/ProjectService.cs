using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Services;

public class ProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public Task<IEnumerable<Project>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken) => _projectRepository.GetByTenantAsync(tenantId, cancellationToken);

    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => _projectRepository.GetByIdAsync(id, cancellationToken);

    public Task CreateAsync(Project project, CancellationToken cancellationToken) => _projectRepository.AddAsync(project, cancellationToken);
}
