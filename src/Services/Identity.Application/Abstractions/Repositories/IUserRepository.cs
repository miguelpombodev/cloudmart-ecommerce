using BuildingBlocks.Abstractions;
using Identity.Domain.Entities;

namespace Identity.Application.Abstractions.Repositories;

public interface IUserRepository : IRepository<User, Guid>
{
  Task<UserAuthenticationProvider> AddUserAuthenticationProviderAsync(
    UserAuthenticationProvider userAuthenticationProvider,
    CancellationToken ct);

  Task<UserAuthenticationProvider?> FindUserAuthenticationByProviderAsync(
    string emailAddress,
    string provider,
    CancellationToken ct);

  Task<User?> FindByEmail(string email, CancellationToken ct);
  Task<RefreshToken> AddRefreshToken(RefreshToken token, CancellationToken ct);
  Task<RefreshToken?> RetrieveLastOldRefreshToken(string refreshTokenHashedValue);
  void UpdateRefreshToken(RefreshToken refreshToken);
  Task AddUserAvatar(UserAvatar userAvatar, CancellationToken ct);
  void UpdateUserAvatar(UserAvatar userAvatar, CancellationToken ct);

  Task AddUserAddressAsync(UserAddress userAddress, CancellationToken ct);
}
