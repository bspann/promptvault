using MediatR;

namespace PromptVault.Application.Commands.DeletePrompt;

public record DeletePromptCommand(Guid Id) : IRequest<Result>;
