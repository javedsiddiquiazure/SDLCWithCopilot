namespace IssueTracker.Domain.Entities;

public class IssueComment
{
    public Guid Id { get; set; }
    public Guid IssueId { get; set; }
    public Issue? Issue { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
