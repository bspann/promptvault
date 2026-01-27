using MediatR;
using PromptVault.Application.Interfaces;

namespace PromptVault.Application.Commands.DeletePrompt;

public class DeletePromptCommandHandler : IRequestHandler<DeletePromptCommand, Result>
{
    private readonly IPromptRepository _repository;

    public DeletePromptCommandHandler(IPromptRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result> Handle(DeletePromptCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(request.Id, cancellationToken);

        if (!exists)
        {
            return Result.NotFound($"Prompt with ID {request.Id} not found");
        }

        await _repository.DeleteAsync(request.Id, cancellationToken);

        return Result.Success();
    }
}
