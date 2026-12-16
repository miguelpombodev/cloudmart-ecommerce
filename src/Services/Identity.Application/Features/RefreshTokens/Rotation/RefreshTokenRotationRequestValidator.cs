using FluentValidation;

namespace Identity.Application.Features.RefreshTokens.Rotation;

public sealed class RefreshTokenRotationRequestValidator : AbstractValidator<RefreshTokenRotationRequest>
{
  public RefreshTokenRotationRequestValidator()
  {
    RuleFor(x => x.OldRefreshToken)
      .NotEmpty()
      .WithMessage("Expired refresh token is required")
      .MinimumLength(10)
      .WithMessage("Invalid refresh token format");
  }
}
