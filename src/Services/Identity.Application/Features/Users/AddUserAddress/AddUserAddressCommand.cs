using BuildingBlocks.Abstractions;
using BuildingBlocks.CQRS;
using MediatR;

namespace Identity.Application.Features.Users.AddUserAddress;

public sealed record AddUserAddressCommand(
  Guid UserId,
  AddUserAddressRequest Request
) : ICommand<Result<Unit>>;
