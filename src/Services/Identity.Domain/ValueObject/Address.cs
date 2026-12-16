using BuildingBlocks.Exceptions;

namespace Identity.Domain.ValueObject;

public sealed class Address : BuildingBlocks.ValueObjects.ValueObject
{
  private Address()
  {
    Street = null!;
    Neighborhood = null!;
    City = null!;
    ZipCode = null!;
  }

  private Address(string street, int number, string neighborhood, string city, string zipCode, bool isPrimary)
  {
    Street = street;
    Number = number;
    Neighborhood = neighborhood;
    City = city;
    ZipCode = zipCode;
    IsPrimary = isPrimary;
  }

  public string Street { get; set; }

  public int Number { get; set; }

  public string Neighborhood { get; set; }

  public string City { get; set; }

  public string ZipCode { get; set; }

  public bool IsPrimary { get; set; }

  public static Address Create(string street, int number, string neighborhood, string city, string zipCode, bool isPrimary)
  {
    if (string.IsNullOrEmpty(street) ||
        string.IsNullOrEmpty(neighborhood) ||
        string.IsNullOrEmpty(city) ||
        string.IsNullOrEmpty(zipCode))
    {
      throw new DomainException(
        "Street or Neighborhood or City or ZipCode cannot be null or empty strings, please check those values"
      );
    }

    if (zipCode.StartsWith('0'))
    {
      throw new DomainException("Address ZipCode has an invalid value, please check it");
    }

    return new Address(street, number, neighborhood, city, zipCode, isPrimary);
  }


  protected override IEnumerable<object?> RetrieveEqualityComponents()
  {
    yield return Street;
    yield return Number;
    yield return Neighborhood;
    yield return City;
    yield return ZipCode;
    yield return IsPrimary;
  }
}
