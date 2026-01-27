using FluentValidation;
using MediatR;

namespace PromptVault.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that runs validation before the handler.
/// This means ALL commands/queries with validators are automatically validated.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // If no validators registered for this request type, just continue
        if (!_validators.Any())
        {
            return await next();
        }

        // Run all validators
        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // Collect all failures
        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        // If any failures, throw ValidationException (caught by middleware)
        if (failures.Count != 0)
        {
            throw new ValidationException(failures);
        }

        // All valid - continue to handler
        return await next();
    }
}
