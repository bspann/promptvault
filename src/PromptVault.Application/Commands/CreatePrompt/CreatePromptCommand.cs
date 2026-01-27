using MediatR;

namespace PromptVault.Application.Commands.CreatePrompt;

/// <summary>
/// Command to create a new prompt.
/// Commands represent "requests to change something".
/// </summary>
public record CreatePromptCommand(
    string Title,
    string Content,
    string ModelType,
    List<string>? Tags = null,
    Guid? OwnerId = null
) : IRequest<Result<Guid>>;
