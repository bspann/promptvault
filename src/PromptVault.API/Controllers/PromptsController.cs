using MediatR;
using Microsoft.AspNetCore.Mvc;
using PromptVault.API.Contracts.Requests;
using PromptVault.API.Contracts.Responses;
using PromptVault.Application;
using PromptVault.Application.Commands.CreatePrompt;
using PromptVault.Application.Commands.UpdatePrompt;
using PromptVault.Application.Commands.DeletePrompt;
using PromptVault.Application.Queries.GetPromptById;
using PromptVault.Application.Queries.SearchPrompts;

namespace PromptVault.API.Controllers;

/// <summary>
/// API controller for prompt operations.
/// Controllers should be thin - just translate HTTP to commands/queries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PromptsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PromptsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get a prompt by ID.
    /// </summary>
    /// <param name="id">The prompt ID</param>
    /// <param name="includeVersions">Whether to include version history</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PromptResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] bool includeVersions = false)
    {
        var query = new GetPromptByIdQuery(id, includeVersions);
        var result = await _mediator.Send(query);

        return result.ErrorType switch
        {
            ErrorType.None => Ok(PromptResponse.FromDto(result.Value!)),
            ErrorType.NotFound => NotFound(new { error = result.Error }),
            _ => BadRequest(new { error = result.Error })
        };
    }

    /// <summary>
    /// Search and list prompts with optional filtering.
    /// </summary>
    /// <param name="q">Search term (searches title and content)</param>
    /// <param name="tag">Filter by tag</param>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Items per page (max 100)</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<PromptResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string? q = null,
        [FromQuery] string? tag = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new SearchPromptsQuery(q, tag, page, pageSize);
        var result = await _mediator.Send(query);

        if (!result.IsSuccess)
        {
            return BadRequest(new { error = result.Error });
        }

        var value = result.Value!;
        var response = new PagedResponse<PromptResponse>(
            value.Items.Select(PromptResponse.FromDto).ToList(),
            value.TotalCount,
            value.Page,
            value.PageSize,
            value.TotalPages,
            value.HasNextPage,
            value.HasPreviousPage
        );

        return Ok(response);
    }

    /// <summary>
    /// Create a new prompt.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreatePromptResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreatePromptRequest request)
    {
        var command = new CreatePromptCommand(
            request.Title,
            request.Content,
            request.ModelType,
            request.Tags
        );

        var result = await _mediator.Send(command);

        return result.ErrorType switch
        {
            ErrorType.None => CreatedAtAction(
                nameof(GetById),
                new { id = result.Value },
                new CreatePromptResponse(result.Value!)),
            ErrorType.Conflict => Conflict(new { error = result.Error }),
            ErrorType.Validation => BadRequest(new { error = result.Error }),
            _ => BadRequest(new { error = result.Error })
        };
    }

    /// <summary>
    /// Update an existing prompt.
    /// </summary>
    /// <param name="id">The prompt ID</param>
    /// <param name="request">Fields to update (all optional)</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePromptRequest request)
    {
        var command = new UpdatePromptCommand(
            id,
            request.Title,
            request.Content,
            request.Tags
        );

        var result = await _mediator.Send(command);

        return result.ErrorType switch
        {
            ErrorType.None => NoContent(),
            ErrorType.NotFound => NotFound(new { error = result.Error }),
            ErrorType.Conflict => Conflict(new { error = result.Error }),
            _ => BadRequest(new { error = result.Error })
        };
    }

    /// <summary>
    /// Delete a prompt.
    /// </summary>
    /// <param name="id">The prompt ID</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeletePromptCommand(id);
        var result = await _mediator.Send(command);

        return result.ErrorType switch
        {
            ErrorType.None => NoContent(),
            ErrorType.NotFound => NotFound(new { error = result.Error }),
            _ => BadRequest(new { error = result.Error })
        };
    }
}
