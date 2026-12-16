using FluentValidation;
using FluentValidation.Validators;

namespace Identity.Application.Features.Users.UpdateUser;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
  public UpdateUserRequestValidator()
  {
    RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required");
    RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required");
    RuleFor(x => x.Email)
      .NotEmpty().
      WithMessage("Email is required").
      EmailAddress(EmailValidationMode.Net4xRegex)
      .WithMessage("Email address is not valid");
  }
}
