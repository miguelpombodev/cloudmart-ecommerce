using Azure;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using BuildingBlocks.Infrastructure.Providers.Storage;
using BuildingBlocks.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Catalog.Infrastructure.Providers.Storage;

public sealed class StorageServiceProvider : IStorageProvider
{
  private const string ContainerName = "catalog-images";

  private const string ImageContentType = "image/png";

  private readonly BlobServiceClient _client;

  private readonly ILogger<StorageServiceProvider> _logger;

  public StorageServiceProvider(ILogger<StorageServiceProvider> logger, IOptions<StorageProvider> options)
  {
    StorageProvider storageProviderValues = options.Value;
    var blobClientOptions = new BlobClientOptions { Retry = { MaxRetries = 3 } };

    _logger = logger;

    var credentials =
      new StorageSharedKeyCredential(storageProviderValues.AccountName, storageProviderValues.AccountKey);

    _client = new BlobServiceClient(
      new Uri(storageProviderValues.StorageUrl),
      credentials,
      blobClientOptions
    );
  }

  public async Task<StorageUploadResponseDto> UploadImage(FileType type, IFormFile file, CancellationToken ct)
  {
    string newFileName = NormalizeImageFileName(type, file.FileName);

    BlobContainerClient blobContainerClient = await CreateContainerIfNotExists(ct);

    _logger.LogInformation(
      "Accessing Azure Blob Container [{BlobContainerName}]",
      blobContainerClient.Name.ToUpperInvariant());

    BlobClient client = RetrieveBlobClient(newFileName, blobContainerClient);

    _logger.LogInformation(
      "Create Blob client for file renamed as {BlobName}, and start to uploaded it",
      newFileName);

    await using Stream data = file.OpenReadStream();
    await client.UploadAsync(data, ct);

    _logger.LogInformation(
      "Blob named as {BlobName} uploaded successfully",
      newFileName);

    return new StorageUploadResponseDto
    (
      client.Uri.AbsoluteUri,
      client.Name,
      ImageContentType
    );
  }

  public Task<string> UploadFile() => throw new NotImplementedException();

  public async Task<bool> DeleteImage(string fileName, CancellationToken ct)
  {
    BlobContainerClient container = await CreateContainerIfNotExists(ct);
    BlobClient client = container.GetBlobClient(fileName);

    await client.DeleteAsync(cancellationToken: ct);

    return true;
  }

  public Task<bool> DeleteFile() => throw new NotImplementedException();

  private async Task<BlobContainerClient> CreateContainerIfNotExists(CancellationToken ct)
  {
    BlobContainerClient container = _client.GetBlobContainerClient(ContainerName);
    Response<bool> exists = await container.ExistsAsync(ct);

    if (!exists)
    {
      await container.CreateAsync(PublicAccessType.BlobContainer, cancellationToken: ct);
    }

    return container;
  }

  private static BlobClient RetrieveBlobClient(
    string fileName,
    BlobContainerClient containerClient)
  {
    BlobClient blobClient = containerClient.GetBlobClient(fileName);

    return blobClient;
  }

  private static string NormalizeImageFileName(FileType type, string fileName)
  {
    string[] lowerFullFileName = fileName.ToLowerInvariant().Replace("-", "_").Replace(" ", "_").Split(".");

    string filename = lowerFullFileName[0];
    string extension = lowerFullFileName[1];

    string newFileName = type switch
    {
      FileType.Image => $"img_{filename}_{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.{extension}",
      FileType.TextFile => $"txt_{filename}_{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.{extension}",
      _ => $"general_{filename}_{DateTimeOffset.UtcNow:yyyyMMddHHmmss}.{extension}"
    };

    return newFileName;
  }
}
