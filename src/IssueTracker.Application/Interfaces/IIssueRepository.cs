using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Interfaces;

public interface IIssueRepository
{
    Task<Issue?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Issue>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken);
    Task AddAsync(Issue issue, CancellationToken cancellationToken);
    Task UpdateAsync(Issue issue, CancellationToken cancellationToken);
}
