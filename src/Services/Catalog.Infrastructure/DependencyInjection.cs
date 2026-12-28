using BuildingBlocks.Extensions.Infrastructure;
using BuildingBlocks.Infrastructure.Providers.Storage;
using BuildingBlocks.Options;
using Catalog.Infrastructure.Providers.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Catalog.Infrastructure;

public static class DependencyInjection
{
  private const string StorageSectionName = "StorageProvider";


  public static IServiceCollection AddProviders(
    this IServiceCollection services,
    IConfiguration configuration,
    IWebHostEnvironment environment)
  {

    services.AddScoped<IStorageProvider, StorageServiceProvider>();

    return services;
  }

  public static IServiceCollection AddProviderOptions(this IServiceCollection services, IConfiguration configuration)
  {
    services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
    services.Configure<OpenTelemetryOptions>(configuration.GetSection(TelemetryServices.OtelSectionName));
    services.Configure<StorageProvider>(configuration.GetSection(StorageSectionName));

    return services;
  }
}
