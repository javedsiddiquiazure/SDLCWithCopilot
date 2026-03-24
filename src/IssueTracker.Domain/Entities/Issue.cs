namespace IssueTracker.Domain.Entities;

public enum IssueStatus { New = 0, Open = 1, InProgress = 2, Resolved = 3, Closed = 4 }
public enum IssuePriority { Low = 0, Medium = 1, High = 2, Critical = 3 }

public class Issue
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; } = IssueStatus.New;
    public IssuePriority Priority { get; set; } = IssuePriority.Medium;
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public ICollection<IssueComment> Comments { get; set; } = new List<IssueComment>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
