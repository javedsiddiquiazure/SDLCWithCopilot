using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Interfaces;

public interface IIssueCommentRepository
{
    Task<IEnumerable<IssueComment>> GetByIssueAsync(Guid issueId, CancellationToken cancellationToken);
    Task<IssueComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(IssueComment comment, CancellationToken cancellationToken);
}
