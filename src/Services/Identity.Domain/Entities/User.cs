using BuildingBlocks.Domain;
using Identity.Domain.ValueObject;

namespace Identity.Domain.Entities;

public sealed class User : Aggregate<Guid>
{
  private readonly List<RefreshToken> _refreshTokens = [];

  private readonly List<UserAuthenticationProvider> _userAuthenticationProviders = [];

  private User()
  {
    Name = null!;
    Email = null!;
    Password = null!;
    Role = null!;
    UserAvatar = null!;
    UserAddresses = [];
  }

  private User(
    CompleteName name,
    Email email,
    Password? password,
    Role role,
    List<UserAddress> userAddresses,
    UserAvatar? userAvatar = null)
  {
    Name = name;
    Email = email;
    Password = password;
    Role = role;
    IsActive = true;
    UserAvatar = userAvatar;
    CreatedAt = DateTimeOffset.UtcNow;
    UpdatedAt = DateTimeOffset.UtcNow;
    UserAddresses = userAddresses;
  }

  public CompleteName Name { get; private set; }

  public Email Email { get; private set; }

  public Password? Password { get; private set; }

  public Role Role { get; private set; }

  public IReadOnlyList<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

  public IReadOnlyList<UserAuthenticationProvider> UserAuthenticationProviders =>
    _userAuthenticationProviders.AsReadOnly();

  public bool IsActive { get; private set; }

  public UserAvatar? UserAvatar { get; private set; }

  public List<UserAddress> UserAddresses { get; private set; }

  public static User Create(
    CompleteName name,
    Email email,
    Password password,
    Role role,
    List<UserAddress>? userAddresses = null,
    UserAvatar? userAvatar = null)
  {
    userAddresses ??= [];

    var user = new User(name, email, password, role, userAddresses, userAvatar) { Id = Guid.NewGuid() };

    return user;
  }

  public void Revoke()
  {
    foreach (RefreshToken tokens in _refreshTokens.Where(token => token.RevokedAt is null))
    {
      tokens.RevokeToken();
    }

    IsActive = false;
  }

  public string RetrieveMaskedEmail()
  {
    string address = Email.Address;

    return $"{address.Substring(address.Length - 4)}{new string('*', address.Length)}";
  }

  public void AddRefreshToken(RefreshToken token) =>
    _refreshTokens.Add(token);

  public void InactivateUser()
  {
    IsActive = false;
    UpdatedAt = DateTimeOffset.UtcNow;
    UpdatedBy = $"{Name}";
  }

  public void SetName(string firstName, string lastName) =>
    Name = CompleteName.Create(firstName, lastName);

  public void SetEmail(string email) =>
    Email = Email.Create(email);

  public void SetAvatar(
    string uri,
    string fileName,
    string contentType
  )
  {
    if (UserAvatar is null)
    {
      UserAvatar = UserAvatar.Create(uri, Id, fileName, contentType);

      return;
    }

    UserAvatar.Update(uri, fileName, contentType);
  }
}
