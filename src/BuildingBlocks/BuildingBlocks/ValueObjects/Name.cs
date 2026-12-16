using System.Text.RegularExpressions;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Validators;

namespace BuildingBlocks.ValueObjects;

public sealed class Name : ValueObject
{
  private Name()
  {
    Value = null!;
  }

  private Name(string value)
  {
    Value = value;
  }

  public string Value { get; set; }

  public static Name Create(string value)
  {
    if (Regex.IsMatch(value, StringsValidators.NameStartedWithNumberRegex))
    {
      throw new DomainException("A Name must not start with any number");
    }

    return new Name(value);
  }

  protected override IEnumerable<object?> RetrieveEqualityComponents()
  {
    yield return Value.ToLower();
  }
}
