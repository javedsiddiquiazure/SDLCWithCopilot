using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Repositories;

public class IssueCommentRepository : IIssueCommentRepository
{
    private readonly IssueTrackerDbContext _context;

    public IssueCommentRepository(IssueTrackerDbContext context) => _context = context;

    public async Task<IEnumerable<IssueComment>> GetByIssueAsync(Guid issueId, CancellationToken cancellationToken) => await _context.IssueComments.AsNoTracking().Where(x => x.IssueId == issueId).ToListAsync(cancellationToken);

    public async Task<IssueComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => await _context.IssueComments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task AddAsync(IssueComment comment, CancellationToken cancellationToken)
    {
        _context.IssueComments.Add(comment);
        return _context.SaveChangesAsync(cancellationToken);
    }
}
