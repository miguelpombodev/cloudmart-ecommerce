using BuildingBlocks.Abstractions;
using Carter;
using Identity.Application.Features.Users.AddUserAddress;
using Identity.Application.Features.Users.GetInformations;
using Mapster;
using MediatR;

namespace Cloudmart.Identity.Features.Users.AddUserAddress;

/// <inheritdoc />
public sealed class AddUserAddressEndpoint : ICarterModule
{
  /// <inheritdoc />
  public void AddRoutes(IEndpointRouteBuilder app)
  {
    app.MapPost("/user/address", async (
        AddUserAddressRequest request, ICurrentUser currentUser, ISender sender, CancellationToken cancellationToken) =>
      {
        Guid userId = currentUser.UserId;

        if (
          string.IsNullOrWhiteSpace(userId.ToString()) &&
          currentUser.IsAuthenticated)
        {
          return Results.Unauthorized();
        }

        AddUserAddressCommand query = new AddUserAddressCommand(userId, request);

        Result<Unit> result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
          return Results.Problem(
            statusCode: result.Error.StatusCode,
            detail: result.Error.Description,
            title: result.Error.InternalCode);
        }

        return Results.Ok();
      })
      .RequireAuthorization()
      .WithName("AddUserAddress")
      .Produces(StatusCodes.Status200OK)
      .ProducesProblem(StatusCodes.Status401Unauthorized)
      .ProducesProblem(StatusCodes.Status400BadRequest)
      .WithSummary("Add a new address for authenticated user");
  }
}
