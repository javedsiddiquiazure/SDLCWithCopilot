using IssueTracker.Application.Interfaces;
using IssueTracker.Application.Services;
using IssueTracker.Domain.Entities;
using FluentAssertions;
using Moq;

namespace IssueTracker.Tests.Services;

public class IssueServiceTests
{
    [Fact]
    public async Task CreateAsync_Adds_Issue()
    {
        var issue = new Issue { Id = Guid.NewGuid(), Title = "Bug" };
        var mockRepo = new Mock<IIssueRepository>();
        mockRepo.Setup(x => x.AddAsync(issue, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new IssueService(mockRepo.Object);
        await service.CreateAsync(issue, CancellationToken.None);

        mockRepo.Verify(x => x.AddAsync(issue, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_Updates_IssueTimestamp()
    {
        var issue = new Issue { Id = Guid.NewGuid(), Title = "Bug" };
        var mockRepo = new Mock<IIssueRepository>();
        mockRepo.Setup(x => x.UpdateAsync(It.IsAny<Issue>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new IssueService(mockRepo.Object);
        await service.UpdateAsync(issue, CancellationToken.None);

        issue.UpdatedAt.Should().HaveValue();
        mockRepo.Verify(x => x.UpdateAsync(issue, It.IsAny<CancellationToken>()), Times.Once);
    }
}
