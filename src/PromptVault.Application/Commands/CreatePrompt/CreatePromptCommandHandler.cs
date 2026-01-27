using MediatR;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Application.Commands.CreatePrompt;

/// <summary>
/// Handles the CreatePromptCommand.
/// Handlers contain the "how" - the actual work of creating a prompt.
/// </summary>
public class CreatePromptCommandHandler : IRequestHandler<CreatePromptCommand, Result<Guid>>
{
    private readonly IPromptRepository _repository;

    public CreatePromptCommandHandler(IPromptRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<Guid>> Handle(CreatePromptCommand request, CancellationToken cancellationToken)
    {
        // Business rule: titles must be unique
        if (await _repository.TitleExistsAsync(request.Title, null, cancellationToken))
        {
            return Result<Guid>.Conflict("A prompt with this title already exists");
        }

        // Create the domain entity
        var modelType = new ModelType(request.ModelType);
        var prompt = new Prompt(request.Title, request.Content, modelType, request.OwnerId);

        // Add tags if provided
        if (request.Tags != null)
        {
            foreach (var tag in request.Tags)
            {
                prompt.AddTag(tag);
            }
        }

        // Persist through the repository
        await _repository.AddAsync(prompt, cancellationToken);

        // Return the new ID
        return Result<Guid>.Success(prompt.Id);
    }
}
