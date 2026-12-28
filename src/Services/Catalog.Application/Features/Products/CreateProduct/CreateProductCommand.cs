using BuildingBlocks.Abstractions;
using BuildingBlocks.CQRS;
using MediatR;

namespace Catalog.Application.Features.Products.CreateProduct;

public record CreateProductCommand(
 Guid UserId,
 CreateProductRequest Request) : ICommand<Result<Unit>>;
