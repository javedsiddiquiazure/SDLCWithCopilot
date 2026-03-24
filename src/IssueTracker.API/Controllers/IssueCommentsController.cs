using IssueTracker.Application.Services;
using IssueTracker.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssueCommentsController : ControllerBase
{
    private readonly IssueCommentService _commentService;

    public IssueCommentsController(IssueCommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("issue/{issueId:guid}")]
    public async Task<IActionResult> GetByIssue(Guid issueId, CancellationToken cancellationToken)
    {
        var comments = await _commentService.GetByIssueAsync(issueId, cancellationToken);
        return Ok(comments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var comment = await _commentService.GetByIdAsync(id, cancellationToken);
        if (comment is null) return NotFound();
        return Ok(comment);
    }

    [HttpPost("issue/{issueId:guid}")]
    public async Task<IActionResult> Create(Guid issueId, [FromBody] IssueComment request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.IssueId = issueId;
        request.CreatedAt = DateTime.UtcNow;

        await _commentService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }
}
