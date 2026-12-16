using System.Text.RegularExpressions;
using BuildingBlocks.Exceptions;
using BuildingBlocks.Validators;

namespace Identity.Domain.ValueObject;

public class CompleteName : BuildingBlocks.ValueObjects.ValueObject
{
  private CompleteName()
  {
    FirstName = null!;
    LastName = null!;
  }

  private CompleteName(string firstName, string lastName)
  {
    FirstName = firstName;
    LastName = lastName;
  }

  public string FirstName { get; }

  public string LastName { get; }

  public string Initials => $"{char.ToUpper(FirstName[0])}{char.ToUpper(LastName[0])}";

  public static CompleteName Create(string firstName, string lastName)
  {
    if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
    {
      throw new DomainException("First and Last Names must have any value");
    }

    if (Regex.IsMatch(firstName, StringsValidators.NameStartedWithNumberRegex) ||
        Regex.IsMatch(lastName, StringsValidators.NameStartedWithNumberRegex))
    {
      throw new DomainException("First and Last Names must not start with any number");
    }

    return new CompleteName(firstName, lastName);
  }

  public override string ToString() =>
   $"{FirstName} {LastName}";

  protected override IEnumerable<object?> RetrieveEqualityComponents()
  {
    yield return FirstName.ToLower();
    yield return LastName.ToLower();
  }

}
