using FluentValidation;
using NexusProject.Logic.Commands.CalculateCurrency;

namespace NexusProject.Logic.Validators;

public class CalculateCurrencyCommandValidator : AbstractValidator<CalculateCurrencyCommand>
{
    public CalculateCurrencyCommandValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .WithMessage("Url cannot be empty");

        RuleFor(x => x.CurrencyACode)
            .NotEmpty()
            .WithMessage("Source currency code cannot be empty");

        RuleFor(x => x.CurrencyBCode)
            .NotEmpty()
            .WithMessage("Target currency code cannot be empty");

        RuleFor(x => x.StartDate)
               .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
               .WithMessage("Date cannot be in the future");

        RuleFor(x => x.EndDate)
               .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
               .WithMessage("Date cannot be in the future");
    }
}
