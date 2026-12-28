using BuildingBlocks.Abstractions;
using BuildingBlocks.CQRS;
using BuildingBlocks.Infrastructure.Persistence;
using Identity.Application.Abstractions.Repositories;
using Identity.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Registry;

namespace Identity.Application.Features.Users.AddUserAddress;

public class AddUserAddressCommandHandler : ICommandHandler<AddUserAddressCommand, Result<Unit>>
{
  private readonly ResiliencePipeline _databasePipeline;

  private readonly ILogger<AddUserAddressCommandHandler> _logger;


  private readonly IUserRepository _repository;

  private readonly IUnitOfWork _uow;


  public AddUserAddressCommandHandler(
    ILogger<AddUserAddressCommandHandler> logger,
    ResiliencePipelineProvider<string> pipelineProvider,
    IUserRepository repository,
    IUnitOfWork uow)
  {
    _databasePipeline = pipelineProvider.GetPipeline("database-operations");
    _logger = logger;
    _repository = repository;
    _uow = uow;
  }

  public async Task<Result<Unit>> Handle(AddUserAddressCommand request, CancellationToken cancellationToken)
  {
    User? user =
      await _databasePipeline.ExecuteAsync(
        async ct => await _repository.FindByIdAsync(request.UserId, ct),
        cancellationToken);

    if (user is null)
    {
      return Result<Unit>.Failure(Error.Conflict("User not registered!"));
    }

    bool hasUserMoreAddressThanOne = user.UserAddresses.Exists(x => x.IsPrimary);

    var userAddress = UserAddress.Create(
      request.UserId,
      request.Request.Street,
      request.Request.Number,
      request.Request.Neighborhood,
      request.Request.City,
      request.Request.ZipCode,
      !hasUserMoreAddressThanOne);

    await _databasePipeline.ExecuteAsync(async ct =>
    {
      await _repository.AddUserAddressAsync(userAddress, ct);
      await _uow.SaveChangesAsync(ct);
    }, cancellationToken);

    _logger.LogInformation("New user address added for {Address}", user.Id);

    return Result<Unit>.Success(new Unit());
  }
}
