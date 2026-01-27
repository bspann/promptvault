using FluentValidation;

namespace PromptVault.Application.Commands.CreatePrompt;

/// <summary>
/// Validates CreatePromptCommand before it reaches the handler.
/// FluentValidation provides a clean, readable way to define validation rules.
/// </summary>
public class CreatePromptCommandValidator : AbstractValidator<CreatePromptCommand>
{
    public CreatePromptCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required")
            .MaximumLength(50000).WithMessage("Content cannot exceed 50,000 characters");

        RuleFor(x => x.ModelType)
            .NotEmpty().WithMessage("Model type is required");

        // Validate each tag if tags are provided
        RuleForEach(x => x.Tags)
            .MaximumLength(50).WithMessage("Each tag cannot exceed 50 characters")
            .When(x => x.Tags != null && x.Tags.Count > 0);

        // Limit total number of tags
        RuleFor(x => x.Tags)
            .Must(tags => tags == null || tags.Count <= 20)
            .WithMessage("Cannot have more than 20 tags");
    }
}
