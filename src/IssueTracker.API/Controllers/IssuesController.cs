using IssueTracker.Application.Services;
using IssueTracker.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
    private readonly IssueService _issueService;

    public IssuesController(IssueService issueService) => _issueService = issueService;

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId, CancellationToken cancellationToken)
    {
        var issues = await _issueService.GetByProjectAsync(projectId, cancellationToken);
        return Ok(issues);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var issue = await _issueService.GetByIdAsync(id, cancellationToken);
        if (issue is null) return NotFound();
        return Ok(issue);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Issue request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.CreatedAt = DateTime.UtcNow;
        await _issueService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Issue request, CancellationToken cancellationToken)
    {
        var existing = await _issueService.GetByIdAsync(id, cancellationToken);
        if (existing is null) return NotFound();

        existing.Title = request.Title;
        existing.Description = request.Description;
        existing.Status = request.Status;
        existing.Priority = request.Priority;
        existing.ProjectId = request.ProjectId;

        await _issueService.UpdateAsync(existing, cancellationToken);
        return NoContent();
    }
}
