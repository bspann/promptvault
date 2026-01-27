using MediatR;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;

namespace PromptVault.Application.Queries.SearchPrompts;

public class SearchPromptsQueryHandler : IRequestHandler<SearchPromptsQuery, Result<PagedResult<PromptDto>>>
{
    private readonly IPromptRepository _repository;

    public SearchPromptsQueryHandler(IPromptRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PagedResult<PromptDto>>> Handle(SearchPromptsQuery request, CancellationToken cancellationToken)
    {
        // Validate pagination parameters
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var (items, totalCount) = await _repository.GetPagedAsync(
            page,
            pageSize,
            request.SearchTerm,
            request.Tag,
            cancellationToken
        );

        var dtos = items.Select(p => PromptDto.FromEntity(p)).ToList();

        var result = new PagedResult<PromptDto>(dtos, totalCount, page, pageSize);

        return Result<PagedResult<PromptDto>>.Success(result);
    }
}
