using IssueTracker.Application.Interfaces;
using IssueTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Repositories;

public class IssueRepository : IIssueRepository
{
    private readonly IssueTrackerDbContext _context;

    public IssueRepository(IssueTrackerDbContext context) => _context = context;

    public Task AddAsync(Issue issue, CancellationToken cancellationToken)
    {
        _context.Issues.Add(issue);
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Issue?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => await _context.Issues.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IEnumerable<Issue>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken) => await _context.Issues.AsNoTracking().Where(x => x.ProjectId == projectId).ToListAsync(cancellationToken);

    public Task UpdateAsync(Issue issue, CancellationToken cancellationToken)
    {
        _context.Issues.Update(issue);
        return _context.SaveChangesAsync(cancellationToken);
    }
}
