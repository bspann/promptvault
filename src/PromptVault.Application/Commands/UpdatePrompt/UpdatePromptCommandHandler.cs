using MediatR;
using PromptVault.Application.Interfaces;

namespace PromptVault.Application.Commands.UpdatePrompt;

public class UpdatePromptCommandHandler : IRequestHandler<UpdatePromptCommand, Result<bool>>
{
    private readonly IPromptRepository _repository;

    public UpdatePromptCommandHandler(IPromptRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> Handle(UpdatePromptCommand request, CancellationToken cancellationToken)
    {
        // Get the existing prompt
        var prompt = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (prompt == null)
        {
            return Result<bool>.NotFound($"Prompt with ID {request.Id} not found");
        }

        // Update title if provided and different
        if (request.Title != null && request.Title != prompt.Title)
        {
            // Check uniqueness
            if (await _repository.TitleExistsAsync(request.Title, request.Id, cancellationToken))
            {
                return Result<bool>.Conflict("A prompt with this title already exists");
            }
            prompt.UpdateTitle(request.Title);
        }

        // Update content if provided (this will create a version if content changed)
        if (request.Content != null)
        {
            prompt.UpdateContent(request.Content, request.UpdatedBy);
        }

        // Replace tags if provided
        if (request.Tags != null)
        {
            prompt.ClearTags();
            foreach (var tag in request.Tags)
            {
                prompt.AddTag(tag);
            }
        }

        await _repository.UpdateAsync(prompt, cancellationToken);

        return Result<bool>.Success(true);
    }
}
