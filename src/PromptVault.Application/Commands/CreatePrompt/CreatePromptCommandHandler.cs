using MediatR;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Application.Commands.CreatePrompt;

public class CreatePromptCommandHandler : IRequestHandler<CreatePromptCommand, Result<Guid>>
{
    private readonly IPromptRepository _repository;

    public CreatePromptCommandHandler(IPromptRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Guid>> Handle(CreatePromptCommand request, CancellationToken ct)
    {
        // Business rule: titles must be unique
        if (await _repository.TitleExistsAsync(request.Title, null, ct))
        {
            return Result<Guid>.Conflict("A prompt with this title already exists");
        }

        // Create domain entity
        var modelType = new ModelType(request.ModelType);
        var prompt = new Prompt(request.Title, request.Content, modelType);

        // Add tags
        if (request.Tags != null)
        {
            foreach (var tag in request.Tags)
            {
                prompt.AddTag(tag);
            }
        }

        await _repository.AddAsync(prompt, ct);

        return Result<Guid>.Success(prompt.Id);
    }
}