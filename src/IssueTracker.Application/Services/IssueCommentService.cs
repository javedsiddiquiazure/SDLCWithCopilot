using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;

namespace IssueTracker.Application.Services;

public class IssueCommentService
{
    private readonly IIssueCommentRepository _commentRepository;

    public IssueCommentService(IIssueCommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public Task<IEnumerable<IssueComment>> GetByIssueAsync(Guid issueId, CancellationToken cancellationToken) => _commentRepository.GetByIssueAsync(issueId, cancellationToken);

    public Task<IssueComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => _commentRepository.GetByIdAsync(id, cancellationToken);

    public Task CreateAsync(IssueComment comment, CancellationToken cancellationToken) => _commentRepository.AddAsync(comment, cancellationToken);
}
