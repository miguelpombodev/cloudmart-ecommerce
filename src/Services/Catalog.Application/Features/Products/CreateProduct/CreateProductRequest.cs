using BuildingBlocks.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace Catalog.Application.Features.Products.CreateProduct;

public sealed record CreateProductRequest(
  string Title,
  string Sku,
  IFormFile File,
  Guid CategoryId,
  string Description,
  List<string> Tags,
  Guid BrandId,
  decimal Price,
  int? StockQuantity = 0);
