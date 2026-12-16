using FluentAssertions;
using FluentValidation.Results;
using Identity.Application.Features.Users.Login;
using Microsoft.AspNetCore.Identity.Data;

namespace Identity.Tests.Application.Users.LoginUser;

public class LoginRequestValidatorTests
{
  private readonly LoginRequestValidator _validator;

  public LoginRequestValidatorTests()
  {
    _validator = new LoginRequestValidator();
  }

  [Fact]
  public void Validate_WithValidCredentials_ShouldBeValid()
  {
    // Arrange
    var request = new LoginRequest { Email = "john@test.com", Password = "Password@123!" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeTrue();
    result.Errors.Should().BeEmpty();
  }

  [Fact]
  public void Validate_WithEmptyEmail_ShouldBeInvalid()
  {
    // Arrange
    var request = new LoginRequest { Email = string.Empty, Password = "Password@123!" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().Contain(error =>
      error.PropertyName == nameof(LoginRequest.Email) &&
      error.ErrorMessage == "Email is required");
  }

  [Fact]
  public void Validate_WithInvalidEmail_ShouldBeInvalid()
  {
    // Arrange
    var request = new LoginRequest { Email = "invalid-email", Password = "Password@123!" };
    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().Contain(error =>
      error.PropertyName == nameof(LoginRequest.Email) &&
      error.ErrorMessage == "Email address is not valid");
  }

  [Theory]
  [InlineData("john")]
  [InlineData("john@")]
  [InlineData("@test.com")]
  [InlineData("john@test")]
  [InlineData("john.test.com")]
  public void Validate_WithInvalidEmailFormat_ShouldReturnEmailFormatError(
    string email)
  {
    // Arrange
    var request = new LoginRequest { Email = email, Password = "Password@123!" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().Contain(error =>
      error.PropertyName == nameof(LoginRequest.Email) &&
      error.ErrorMessage == "Email address is not valid");
  }

  [Theory]
  [InlineData("john@test.com")]
  [InlineData("john.doe@test.com")]
  [InlineData("john+login@test.com")]
  [InlineData("john_doe@test.com")]
  public void Validate_WithValidEmail_ShouldNotHaveEmailErrors(
    string email)
  {
    // Arrange
    var request = new LoginRequest { Email = email, Password = "Password@123!" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.Errors
      .Where(error => error.PropertyName == nameof(LoginRequest.Email))
      .Should()
      .BeEmpty();
  }

  [Fact]
  public void Validate_WithPasswordShorterThan8Characters_ShouldBeInvalid()
  {
    // Arrange
    var request = new LoginRequest { Email = "john@test.com", Password = "1234567" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().ContainSingle(error =>
      error.PropertyName == nameof(LoginRequest.Password) &&
      error.ErrorMessage == "Password must have at least 8 characters");
  }

  [Fact]
  public void Validate_WithPasswordExactly8Characters_ShouldBeValid()
  {
    // Arrange
    var request = new LoginRequest { Email = "john@test.com", Password = "JonhTest123!@" };
    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeTrue();
  }

  [Theory]
  [InlineData("1234567")]
  [InlineData("short")]
  [InlineData("123")]
  public void Validate_WithPasswordShorterThan8Characters_ShouldReturnPasswordError(
    string password)
  {
    // Arrange
    var request = new LoginRequest { Email = "john@test.com", Password = password };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.Errors.Should().ContainSingle(error =>
      error.PropertyName == nameof(LoginRequest.Password) &&
      error.ErrorMessage == "Password must have at least 8 characters");
  }

  [Theory]
  [InlineData("12345678")]
  [InlineData("Password")]
  [InlineData("Password@123!")]
  [InlineData("abcdefghijk")]
  public void Validate_WithPasswordOfAtLeast8Characters_ShouldNotHavePasswordErrors(
    string password)
  {
    // Arrange
    var request = new LoginRequest { Email = "john@test.com", Password = password };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.Errors
      .Where(error => error.PropertyName == nameof(LoginRequest.Password))
      .Should()
      .BeEmpty();
  }

  [Fact]
  public void Validate_WithValidEmailAndShortPassword_ShouldOnlyReturnPasswordError()
  {
    // Arrange
    var request = new LoginRequest { Email = "john@test.com", Password = "1234567" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().ContainSingle();

    result.Errors.Should().Contain(error =>
      error.PropertyName == nameof(LoginRequest.Password) &&
      error.ErrorMessage == "Password must have at least 8 characters");
  }

  [Fact]
  public void Validate_WithInvalidEmailAndValidPassword_ShouldOnlyReturnEmailError()
  {
    // Arrange
    var request = new LoginRequest { Email = "invalid-email", Password = "Password@123!" };

    // Act
    ValidationResult result = _validator.Validate(request);

    // Assert
    result.IsValid.Should().BeFalse();

    result.Errors.Should().ContainSingle();

    result.Errors.Should().Contain(error =>
      error.PropertyName == nameof(LoginRequest.Email) &&
      error.ErrorMessage == "Email address is not valid");
  }
}
