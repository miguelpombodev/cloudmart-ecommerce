using FluentAssertions;
using FluentValidation.Results;
using Identity.Application.Features.RefreshTokens.Rotation;

namespace Identity.Tests.Application.RefreshTokens.RefreshTokenRotation;

public class RefreshTokenRotationRequestValidatorTests
{
  private const string RequiredMessage = "Expired refresh token is required";

  private const string FormatMessage = "Invalid refresh token format";

  private readonly RefreshTokenRotationRequestValidator _validator = new();

  [Fact]
  public void Validate_WithValidRefreshToken_ShouldBeValid()
  {
    // Arrange
    var request = new RefreshTokenRotationRequest("1234567890");

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeTrue();
    result.Errors.Should().BeEmpty();
  }

  [Theory]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Validate_WithMissingRefreshToken_ShouldReturnRequiredError(string? refreshToken)
  {
    // Arrange
    var request = new RefreshTokenRotationRequest(refreshToken!);

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().ContainSingle(error =>
      error.PropertyName == nameof(RefreshTokenRotationRequest.OldRefreshToken) &&
      error.ErrorMessage == RequiredMessage);
  }

  [Theory]
  [InlineData("1")]
  [InlineData("12345")]
  [InlineData("123456789")] // 9 caracteres: logo abaixo do limite
  public void Validate_WithRefreshTokenShorterThan10Characters_ShouldReturnFormatError(string refreshToken)
  {
    // Arrange
    var request = new RefreshTokenRotationRequest(refreshToken);

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().ContainSingle(error =>
      error.PropertyName == nameof(RefreshTokenRotationRequest.OldRefreshToken) &&
      error.ErrorMessage == FormatMessage);
  }

  [Theory]
  [InlineData("1234567890")] // 10 caracteres: o limite exato
  [InlineData("12345678901")]
  [InlineData("abcdefghijklmnopqrstuvwxyz")]
  [InlineData("********************************")]
  public void Validate_WithRefreshTokenOfAtLeast10Characters_ShouldBeValid(string refreshToken)
  {
    // Arrange
    var request = new RefreshTokenRotationRequest(refreshToken);

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeTrue();
  }
}
