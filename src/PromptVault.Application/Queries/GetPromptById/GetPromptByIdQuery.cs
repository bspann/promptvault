using MediatR;
using PromptVault.Application.DTOs;

namespace PromptVault.Application.Queries.GetPromptById;

public record GetPromptByIdQuery(Guid Id, bool IncludeVersions = false) 
    : IRequest<Result<PromptDto>>;