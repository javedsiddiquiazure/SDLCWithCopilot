using IssueTracker.Application.Interfaces;
using IssueTracker.Application.Services;
using IssueTracker.Domain.Entities;
using FluentAssertions;
using Moq;

namespace IssueTracker.Tests.Services;

public class ProjectServiceTests
{
    [Fact]
    public async Task GetByTenantAsync_Returns_Projects_ForGivenTenant()
    {
        var tenantId = Guid.NewGuid();
        var projects = new[]
        {
            new Project { Id = Guid.NewGuid(), Name = "P1", TenantId = tenantId },
            new Project { Id = Guid.NewGuid(), Name = "P2", TenantId = tenantId }
        };

        var mockRepo = new Mock<IProjectRepository>();
        mockRepo.Setup(x => x.GetByTenantAsync(tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(projects);

        var service = new ProjectService(mockRepo.Object);
        var result = await service.GetByTenantAsync(tenantId, CancellationToken.None);

        result.Should().BeEquivalentTo(projects);
        mockRepo.Verify(x => x.GetByTenantAsync(tenantId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
