using Bankomat.Core.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using ValidationException = FluentValidation.ValidationException;

namespace Bankomat.Core.Common;

public class Entity
{
    protected static void Validate<T>(AbstractValidator<T> validator, T data)
    {
        var validationResult = validator.Validate(data);
        ThrowIfNotValid(validationResult);
    }

    protected static async Task ValidateAsync<T>(AbstractValidator<T> validator, T data, CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(data, cancellationToken);
        ThrowIfNotValid(validationResult);
    }

    protected static void CheckRule(IBusinessRule rule)
    {
        var ruleResult = rule.Check();
        if (ruleResult.IsFailed)
        {
            throw new RuleValidationException(ruleResult.Errors);
        }
    }

    private static void ThrowIfNotValid(ValidationResult validationResult)
    {
        // todo: think to implement extension method IsInValid
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);
    }
}