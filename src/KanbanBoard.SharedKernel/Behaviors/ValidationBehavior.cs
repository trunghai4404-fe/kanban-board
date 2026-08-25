namespace KanbanBoard.SharedKernel.Behaviors;

using FluentValidation;
using ValidationException = KanbanBoard.SharedKernel.Exceptions.ValidationException;
using KanbanBoard.SharedKernel.Exceptions;
using MediatR;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var errors = failures
                .Select(f => new ValidationErrorDetail(f.PropertyName, f.ErrorMessage))
                .ToList();

            throw new ValidationException(errors);
        }

        return await next();
    }
}
