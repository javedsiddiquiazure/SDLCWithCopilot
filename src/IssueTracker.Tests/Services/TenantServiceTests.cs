using IssueTracker.Application.Interfaces;
using IssueTracker.Application.Services;
using IssueTracker.Domain.Entities;
using FluentAssertions;
using Moq;

namespace IssueTracker.Tests.Services;

public class TenantServiceTests
{
    [Fact]
    public async Task GetAllAsync_Returns_AllTenants()
    {
        var tenants = new[] { new Tenant { Id = Guid.NewGuid(), Name = "T1" }, new Tenant { Id = Guid.NewGuid(), Name = "T2" } };
        var mockRepo = new Mock<ITenantRepository>();
        mockRepo.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(tenants);

        var service = new TenantService(mockRepo.Object);
        var result = await service.GetAllAsync(CancellationToken.None);

        result.Should().BeEquivalentTo(tenants);
        mockRepo.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_Creates_Tenant()
    {
        var tenant = new Tenant { Id = Guid.NewGuid(), Name = "TNew" };
        var mockRepo = new Mock<ITenantRepository>();
        mockRepo.Setup(x => x.AddAsync(tenant, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new TenantService(mockRepo.Object);
        await service.CreateAsync(tenant, CancellationToken.None);

        mockRepo.Verify(x => x.AddAsync(tenant, It.IsAny<CancellationToken>()), Times.Once);
    }
}
