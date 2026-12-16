using BuildingBlocks.Validators;
using FluentValidation;
using FluentValidation.Validators;

namespace Identity.Application.Features.Users.Register;

public sealed class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
  public RegisterUserRequestValidator()
  {
    RuleFor(x => x.FirstName)
      .NotEmpty()
      .WithMessage("First name is required")
      .NotNull()
      .WithMessage("First name is required")
      .Must(firstName => !firstName.StartsWith("test") || !firstName.StartsWith("user"))
      .WithMessage("Forbidden type of first name");


    RuleFor(x => x.LastName)
      .NotEmpty()
      .WithMessage("Last name is required")
      .NotNull()
      .WithMessage("Last name is required")
      .Must(lastName => !lastName.StartsWith("test") || !lastName.StartsWith("user"))
      .WithMessage("Forbidden type of last name");

    RuleFor(x => x.Email)
      .NotEmpty()
      .WithMessage("Email is required")
      .NotNull()
      .WithMessage("Email is required")
      .EmailAddress(EmailValidationMode.Net4xRegex)
      .WithMessage("Email address is not valid");

    RuleFor(x => x.Password)
      .MinimumLength(8)
      .WithMessage("Password must have at least 8 characters")
      .Matches(SecurityValidators.PasswordRegex);
  }
}
