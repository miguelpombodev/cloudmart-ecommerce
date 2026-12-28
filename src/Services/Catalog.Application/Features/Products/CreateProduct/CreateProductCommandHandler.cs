using BuildingBlocks.Abstractions;
using BuildingBlocks.CQRS;
using BuildingBlocks.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Providers.Storage;
using BuildingBlocks.ValueObjects;
using Catalog.Domain.Entities;
using Catalog.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Registry;

namespace Catalog.Application.Features.Products.CreateProduct;

public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Result<Unit>>
{
  private readonly ApplicationDbContext _context;

  private readonly ResiliencePipeline _databasePipeline;

  private readonly ILogger<CreateProductCommandHandler> _logger;

  private readonly ResiliencePipeline _storagePipeline;

  private readonly IStorageProvider _storageProvider;

  private readonly IUnitOfWork _uow;


  public CreateProductCommandHandler(
    ApplicationDbContext context,
    ResiliencePipelineProvider<string> pipelineProvider,
    ILogger<CreateProductCommandHandler> logger,
    IUnitOfWork uow,
    IStorageProvider storageProvider
  )
  {
    _context = context;
    _databasePipeline = pipelineProvider.GetPipeline("database-operations");
    _storagePipeline = pipelineProvider.GetPipeline("storage-operation");
    _logger = logger;
    _uow = uow;
    _storageProvider = storageProvider;
  }

  public async Task<Result<Unit>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
  {
    bool productExists = await _databasePipeline.ExecuteAsync(async ct =>
        await _context.Products.AsNoTracking().AnyAsync(product => product.Title.Value == command.Request.Title, ct),
      cancellationToken
    );

    if (productExists)
    {
      _logger.LogWarning("User {UserId} attempted to register a product that already exists", command.UserId);

      return Result<Unit>.Failure(
        Error.Conflict("Product already exists in context, please try again with valid data"));
    }

    bool categoryExists = await _databasePipeline.ExecuteAsync(async ct =>
        await _context.Categories.AsNoTracking().AnyAsync(category => category.Id == command.Request.CategoryId, ct),
      cancellationToken
    );

    if (!categoryExists)
    {
      _logger.LogWarning(
        "User {UserId} attempted to register a new product with a non-existing category",
        command.UserId
      );

      return Result<Unit>.Failure(
        Error.NotFound("Informed category does not exist in context, please try again with valid data"));
    }

    bool brandExists = await _databasePipeline.ExecuteAsync(async ct =>
        await _context.Brands.AsNoTracking().AnyAsync(brand => brand.Id == command.Request.BrandId, ct),
      cancellationToken
    );

    if (!brandExists)
    {
      _logger.LogWarning(
        "User {UserId} attempted to register a new product with a non-existing brand",
        command.UserId
      );

      return Result<Unit>.Failure(
        Error.NotFound("Informed brand does not exist in context, please try again with valid data"));
    }

    var product = Product.Create(
      command.Request.Title,
      command.Request.Sku,
      command.Request.CategoryId,
      command.Request.Description,
      command.Request.Tags,
      command.Request.BrandId,
      command.Request.Price,
      command.UserId.ToString()
    );

    StorageUploadResponseDto uploadedImage = await _storagePipeline.ExecuteAsync(async ct =>
        await _storageProvider.UploadImage(
          FileType.Image,
          command.Request.File,
          ct
        ),
      cancellationToken
    );

    _logger.LogInformation(
      "A new product's image was uploaded in storage by user {UserId}, image name {ImageName}",
      command.UserId,
      uploadedImage.Name
    );

    var image = Image.Create(uploadedImage.Uri, uploadedImage.Name, true);

    product.AddImage(image);

    await _context.Products.AddAsync(product, cancellationToken);

    _logger.LogInformation(
      "A new product was registered by user {UserId}",
      command.UserId
    );

    await _uow.SaveChangesAsync(cancellationToken);

    return Result<Unit>.Success(new Unit());
  }
}
