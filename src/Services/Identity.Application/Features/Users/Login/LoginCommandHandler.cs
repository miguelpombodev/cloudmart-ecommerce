using BuildingBlocks.Abstractions;
using BuildingBlocks.CQRS;
using BuildingBlocks.Infrastructure.Persistence;
using Identity.Application.Abstractions.Auth;
using Identity.Application.Abstractions.Repositories;
using Identity.Domain.Entities;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Registry;

namespace Identity.Application.Features.Users.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, Result<LoginResponse>>
{
  private readonly ResiliencePipeline _databasePipeline;

  private readonly ILogger<LoginCommandHandler> _logger;

  private readonly IUserRepository _repository;

  private readonly ITokenService _tokenService;

  private readonly IUnitOfWork _uow;

  public LoginCommandHandler(
    IUserRepository repository,
    ITokenService tokenService,
    IUnitOfWork uow,
    ResiliencePipelineProvider<string> pipelineProvider,
    ILogger<LoginCommandHandler> logger)
  {
    _repository = repository;
    _tokenService = tokenService;
    _uow = uow;
    _databasePipeline = pipelineProvider.GetPipeline("database-operations");
    _logger = logger;
  }

  public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
  {
    User? user = await _databasePipeline
      .ExecuteAsync(async ct => await _repository.FindByEmail(request.Email, ct), cancellationToken);

    if (user?.Password is null || !user.Password.Verify(request.Password) || !user.IsActive)
    {
      return Result<LoginResponse>.Failure(Error.Unauthorized("Invalid Credentials"));
    }

    TokenResult tokenResult = _tokenService.GenerateAccessToken(user);
    string rawRefreshToken = _tokenService.GenerateRefreshToken();
    string hashedRefreshToken = _tokenService.HashRefreshToken(rawRefreshToken);

    var refreshToken = RefreshToken.Create(user.Id, hashedRefreshToken, tokenResult.ExpiresAt);

    await _databasePipeline.ExecuteAsync(async ct =>
    {
      await _repository.AddRefreshToken(refreshToken, ct);
      await _uow.SaveChangesAsync(ct);
    });

    _logger.LogInformation("User {UserEmail} logged successfully", user.RetrieveMaskedEmail());

    return Result<LoginResponse>.Success(
      new LoginResponse(
        tokenResult.AccessToken,
        rawRefreshToken,
        DateTimeOffset.UtcNow.AddMinutes(2),
        tokenResult.TokenType));
  }
}
