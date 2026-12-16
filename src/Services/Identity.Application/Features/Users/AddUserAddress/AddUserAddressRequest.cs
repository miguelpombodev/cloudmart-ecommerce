namespace Identity.Application.Features.Users.AddUserAddress;

/// <summary>
///
/// </summary>
/// <param name="Street"></param>
/// <param name="Number"></param>
/// <param name="Neighborhood"></param>
/// <param name="City"></param>
/// <param name="ZipCode"></param>
public sealed record AddUserAddressRequest(
  string Street,
  int Number,
  string Neighborhood,
  string City,
  string ZipCode);
