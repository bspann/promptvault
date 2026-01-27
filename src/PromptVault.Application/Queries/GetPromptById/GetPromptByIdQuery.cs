using MediatR;
using PromptVault.Application.DTOs;

namespace PromptVault.Application.Queries.GetPromptById;

/// <summary>
/// Query to get a single prompt by ID.
/// Queries represent "requests to read something".
/// </summary>
public record GetPromptByIdQuery(
    Guid Id, 
    bool IncludeVersions = false
) : IRequest<Result<PromptDto>>;
