using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Services;

public class IssueService
{
    private readonly IIssueRepository _issueRepository;

    public IssueService(IIssueRepository issueRepository)
    {
        _issueRepository = issueRepository;
    }

    public Task<IEnumerable<Issue>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken) => _issueRepository.GetByProjectAsync(projectId, cancellationToken);

    public Task<Issue?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => _issueRepository.GetByIdAsync(id, cancellationToken);

    public Task CreateAsync(Issue issue, CancellationToken cancellationToken) => _issueRepository.AddAsync(issue, cancellationToken);

    public Task UpdateAsync(Issue issue, CancellationToken cancellationToken)
    {
        issue.UpdatedAt = DateTime.UtcNow;
        return _issueRepository.UpdateAsync(issue, cancellationToken);
    }
}
