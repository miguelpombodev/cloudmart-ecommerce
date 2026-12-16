using FluentValidation;

namespace Identity.Application.Features.Users.AddUserAddress;

public sealed class AddUserAddressRequestValidator : AbstractValidator<AddUserAddressRequest>
{
  public AddUserAddressRequestValidator()
  {
    RuleFor(x => x.Street).NotEmpty().WithMessage("Street name is required");
    RuleFor(x => x.City).NotEmpty().WithMessage("City name is required");
    RuleFor(x => x.Neighborhood).NotEmpty().WithMessage("Neighborhood name is required");
    RuleFor(x => x.Number).NotEmpty().WithMessage("Street number is required");
    RuleFor(x => x.ZipCode).NotEmpty().WithMessage("Zipcode is required");
  }
}
