using MediatR;

namespace PromptVault.Application.Commands.UpdatePrompt;

public record UpdatePromptCommand(
    Guid Id,
    string? Title = null,
    string? Content = null,
    List<string>? Tags = null,
    string? UpdatedBy = null
) : IRequest<Result<bool>>;
