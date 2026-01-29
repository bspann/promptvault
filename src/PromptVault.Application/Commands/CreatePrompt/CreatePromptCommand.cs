using MediatR;

namespace PromptVault.Application.Commands.CreatePrompt;

public record CreatePromptCommand(
    string Title,
    string Content,
    string ModelType,
    List<string>? Tags = null
) : IRequest<Result<Guid>>;