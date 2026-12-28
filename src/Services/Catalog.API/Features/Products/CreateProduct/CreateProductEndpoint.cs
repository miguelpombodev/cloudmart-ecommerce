using BuildingBlocks.Abstractions;
using Carter;
using Catalog.Application.Features.Products.CreateProduct;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Cloudmart.Catalog.Features.Products.CreateProduct;

/// <inheritdoc />
public sealed class CreateProductEndpoint : ICarterModule
{
  /// <inheritdoc />
  public void AddRoutes(IEndpointRouteBuilder app)
  {
    app.MapPost("/products", async (
        [FromForm] CreateProductRequest request,
        ICurrentUser currentUser,
        ISender sender,
        CancellationToken cancellationToken) =>
      {
        Guid userId = currentUser.UserId;

        if (
          string.IsNullOrWhiteSpace(userId.ToString()) &&
          currentUser.IsAuthenticated)
        {
          return Results.Unauthorized();
        }

        CreateProductCommand query = new(userId, request);

        Result<Unit> result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
          return Results.Problem(
            statusCode: result.Error.StatusCode,
            detail: result.Error.Description,
            title: result.Error.InternalCode);
        }

        return Results.Created();
      })
      .RequireAuthorization()
      .WithName("CreateProduct")
      .Produces(StatusCodes.Status201Created)
      .ProducesProblem(StatusCodes.Status400BadRequest)
      .WithSummary("Create new product")
      .WithDescription("Create a new product with a primary image");
  }
}
