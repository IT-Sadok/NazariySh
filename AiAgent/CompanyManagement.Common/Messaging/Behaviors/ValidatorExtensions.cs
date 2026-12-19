using FluentValidation;
using FluentValidation.Results;

namespace CompanyManagement.Common.Messaging.Behaviors;

internal static class ValidatorExtensions
{
    public static async Task ValidateAllAndThrowAsync<T>(
        this IEnumerable<IValidator<T>> validators,
        T instance,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<T>(instance);
        var failures = new List<ValidationFailure>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }
    }
}
