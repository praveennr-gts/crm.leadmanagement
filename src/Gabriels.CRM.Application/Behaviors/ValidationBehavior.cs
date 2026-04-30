using FluentValidation;
using Gabriels.CRM.Shared.Exceptions;
using MediatR;

namespace Gabriels.CRM.Application.Behaviors;

/// <summary>
/// Runs all FluentValidation validators for a request before the handler executes.
/// Replaces the manual validation calls in each BusinessLayer service.
/// FluentValidation 11: DependentRules() replaced with When() predicates.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var failures = (await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, ct))))
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count == 0)
            return await next();

        var errors = failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(f => f.ErrorMessage).ToArray());

        throw new Shared.Exceptions.ValidationException(errors);
    }
}
