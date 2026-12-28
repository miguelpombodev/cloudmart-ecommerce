using BuildingBlocks.Domain;
using BuildingBlocks.Exceptions;
using BuildingBlocks.ValueObjects;
using Catalog.Domain.ValueObject;

namespace Catalog.Domain.Entities;

public sealed class Product : Aggregate<Guid>
{
  private readonly List<Image> _images = [];

  private Product()
  {
    Title = null!;
    Sku = null!;
    Description = null!;
    Price = null!;
    Tags = null!;
  }

  private Product(
    Name title,
    string sku,
    Guid categoryId,
    string description,
    List<string> tags,
    Guid brandId,
    Money price,
    int stockQuantity,
    bool isActive)
  {
    Title = title;
    Sku = sku;
    CategoryId = categoryId;
    Description = description;
    Price = price;
    StockQuantity = stockQuantity;
    BrandId = brandId;
    Tags = tags;
    IsActive = isActive;
    CreatedAt = DateTimeOffset.UtcNow;
    UpdatedAt = DateTimeOffset.UtcNow;
  }

  public Name Title { get; private set; }

  public string Sku { get; private set; }

  public string Description { get; private set; }

  public List<string> Tags { get; private set; }

  public Guid CategoryId { get; private set; }

  public Money Price { get; private set; }

  public Guid BrandId { get; private set; }

  public int StockQuantity { get; private set; }

  public bool IsActive { get; private set; }

  public IReadOnlyList<Image> Images => _images.AsReadOnly();

  public static Product Create(
    string title,
    string sku,
    Guid categoryId,
    string description,
    List<string> tags,
    Guid brandId,
    decimal price,
    string createdBy,
    string currency = "EUR",
    int stockQuantity = 0,
    bool isActive = true)
  {
    var name = Name.Create(title);
    var money = Money.Create(price, currency);

    return new Product(
      name,
      sku,
      categoryId,
      description,
      tags,
      brandId,
      money,
      stockQuantity,
      isActive
    )
    {
      Id = Guid.NewGuid(),
      CreatedBy = createdBy,
      UpdatedBy = createdBy
    };
  }

  public void AddImage(Image image)
  {
    if (image.IsPrimary && _images.Any(i => i.IsPrimary))
    {
      throw new DomainException("Product already has a primary image");
    }

    _images.Add(image);
  }

  public bool IsAvalaible() =>
    StockQuantity == 0;
}
