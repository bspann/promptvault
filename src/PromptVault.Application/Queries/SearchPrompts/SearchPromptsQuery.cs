using MediatR;
using PromptVault.Application.DTOs;

namespace PromptVault.Application.Queries.SearchPrompts;

public record SearchPromptsQuery(
    string? SearchTerm = null,
    string? Tag = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<PromptDto>>>;
