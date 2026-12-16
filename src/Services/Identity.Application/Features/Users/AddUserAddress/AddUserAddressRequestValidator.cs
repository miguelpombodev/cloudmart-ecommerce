using System.Text.RegularExpressions;
using BuildingBlocks.Validators;
using FluentValidation;

namespace Identity.Application.Features.Users.AddUserAddress;

public sealed class AddUserAddressRequestValidator : AbstractValidator<AddUserAddressRequest>
{
  public AddUserAddressRequestValidator()
  {
    RuleFor(x => x.Street)
      .NotEmpty()
      .WithMessage("Street name is required")
      .NotNull()
      .WithMessage("Street name is required")
      .MaximumLength(100)
      .WithMessage("Street name must have less than 100 character")
      .Custom((street, context) =>
      {
        if (Regex.IsMatch(street, StringsValidators.NameStartedWithNumberRegex))
        {
          context.AddFailure("Street name cannot start with a number");
        }
      });

    RuleFor(x => x.City)
      .NotEmpty()
      .WithMessage("City name is required")
      .NotNull()
      .WithMessage("City name is required")
      .MaximumLength(100)
      .WithMessage("City name must have less than 100 character")
      .Custom((city, context) =>
      {
        if (Regex.IsMatch(city, StringsValidators.NameStartedWithNumberRegex))
        {
          context.AddFailure("City name cannot start with a number");
        }
      });

    RuleFor(x => x.Neighborhood)
      .NotEmpty()
      .WithMessage("Neighborhood name is required")
      .NotNull()
      .WithMessage("Neighborhood name is required")
      .MaximumLength(100)
      .WithMessage("Neighborhood name must have less than 100 character")
      .Custom((neighborhood, context) =>
      {
        if (Regex.IsMatch(neighborhood, StringsValidators.NameStartedWithNumberRegex))
        {
          context.AddFailure("Neighborhood name cannot start with a number");
        }
      });

    RuleFor(x => x.Number)
      .NotEmpty()
      .WithMessage("Street number is required")
      .NotNull()
      .WithMessage("Street number is required")
      .NotEqual(0)
      .WithMessage("Street number cannot be zero")
      .GreaterThan(0)
      .WithMessage("Street number cannot be negative");

    RuleFor(x => x.ZipCode)
      .NotEmpty()
      .WithMessage("Zipcode is required")
      .NotNull()
      .WithMessage("Zipcode is required")
      .Must(address => !address.StartsWith('0'))
      .WithMessage("Zipcode has an invalid value, please check it")
      .Length(7)
      .WithMessage("Zipcode has invalid length, it should have 7 digits");
  }
}
