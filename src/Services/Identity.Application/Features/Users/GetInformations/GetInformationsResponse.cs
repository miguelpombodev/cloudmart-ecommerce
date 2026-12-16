using BuildingBlocks.ValueObjects;
using Identity.Domain.ValueObject;

namespace Identity.Application.Features.Users.GetInformations;

public sealed record GetInformationsResponse(
  string Name,
  string Email,
  bool HasAvatar,
  Image? Avatar,
  string Initials,
  List<Address> Addresses,
  DateTimeOffset? CreatedAt
  );
