using MediatR;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;

namespace PromptVault.Application.Queries.GetPromptById;

public class GetPromptByIdQueryHandler : IRequestHandler<GetPromptByIdQuery, Result<PromptDto>>
{
    private readonly IPromptRepository _repository;

    public GetPromptByIdQueryHandler(IPromptRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PromptDto>> Handle(GetPromptByIdQuery request, CancellationToken cancellationToken)
    {
        // Choose query based on whether versions are needed
        var prompt = request.IncludeVersions
            ? await _repository.GetByIdWithVersionsAsync(request.Id, cancellationToken)
            : await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (prompt == null)
        {
            return Result<PromptDto>.NotFound($"Prompt with ID {request.Id} not found");
        }

        // Map to DTO before returning
        return Result<PromptDto>.Success(PromptDto.FromEntity(prompt, request.IncludeVersions));
    }
}
