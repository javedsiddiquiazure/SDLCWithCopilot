using IssueTracker.Application.Interfaces;
using IssueTracker.Application.Services;
using IssueTracker.Domain.Entities;
using FluentAssertions;
using Moq;

namespace IssueTracker.Tests.Services;

public class IssueCommentServiceTests
{
    [Fact]
    public async Task GetByIssueAsync_Returns_Comments_ForIssue()
    {
        var issueId = Guid.NewGuid();
        var comments = new[]
        {
            new IssueComment { Id = Guid.NewGuid(), IssueId = issueId, Author = "Alice", Content = "Test" }
        };

        var mockRepo = new Mock<IIssueCommentRepository>();
        mockRepo.Setup(x => x.GetByIssueAsync(issueId, It.IsAny<CancellationToken>())).ReturnsAsync(comments);

        var service = new IssueCommentService(mockRepo.Object);
        var result = await service.GetByIssueAsync(issueId, CancellationToken.None);

        result.Should().BeEquivalentTo(comments);
        mockRepo.Verify(x => x.GetByIssueAsync(issueId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
