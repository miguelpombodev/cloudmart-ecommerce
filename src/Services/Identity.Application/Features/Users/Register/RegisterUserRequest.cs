namespace Identity.Application.Features.Users.Register;

/// <summary>
/// </summary>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="Email"></param>
/// <param name="Password"></param>
public record RegisterUserRequest(
  string FirstName,
  string LastName,
  string Email,
  string Password);
