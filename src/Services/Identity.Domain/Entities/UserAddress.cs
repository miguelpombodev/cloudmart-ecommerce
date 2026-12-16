using BuildingBlocks.Domain;

namespace Identity.Domain.Entities;

public sealed class UserAddress : Entity<Guid>
{
  private UserAddress()
  {
    Street = null!;
    Neighborhood = null!;
    City = null!;
    ZipCode = null!;
  }

  private UserAddress(
    Guid userId,
    string street,
    int number,
    string neighborhood,
    string city,
    string zipCode,
    bool isPrimary = true)
  {
    UserId = userId;
    Street = street;
    Number = number;
    Neighborhood = neighborhood;
    City = city;
    ZipCode = zipCode;
    IsPrimary = isPrimary;
    CreatedAt = DateTimeOffset.UtcNow;
    UpdatedAt = DateTimeOffset.UtcNow;
  }

  public Guid UserId { get; set; }

  public string Street { get; set; }

  public int Number { get; set; }

  public string Neighborhood { get; set; }

  public string City { get; set; }

  public string ZipCode { get; set; }

  public bool IsPrimary { get; set; }

  public static UserAddress Create(
    Guid userId,
    string street,
    int number,
    string neighborhood,
    string city,
    string zipCode,
    bool isPrimary = true) =>
    new UserAddress(userId, street, number, neighborhood, city, zipCode, isPrimary) { Id = Guid.NewGuid() };

  public void SetAddressPrimary() =>
    IsPrimary = false;


}
