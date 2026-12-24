using FluentValidation;
using MediatR;

namespace HardwareEcommerce.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();
        if (failures.Count == 0)
        {
            return await next();
        }

        var errors = failures
            .Select(f => ErrorOr.Error.Validation(
                "validation_failed",
                f.ErrorMessage,
                new Dictionary<string, object> { ["field"] = ToCamelCase(f.PropertyName) }))
            .ToList();

        var responseType = typeof(TResponse);
        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(ErrorOr.ErrorOr<>))
        {
            var valueType = responseType.GetGenericArguments()[0];
            var fromMethod = typeof(ErrorOr.ErrorOr<>).MakeGenericType(valueType)
                .GetMethod("From", [typeof(List<ErrorOr.Error>)]);
            if (fromMethod is not null)
            {
                return (TResponse)fromMethod.Invoke(null, [errors])!;
            }
        }

        throw new ValidationException(failures);
    }

    private static string ToCamelCase(string value) =>
        string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}
