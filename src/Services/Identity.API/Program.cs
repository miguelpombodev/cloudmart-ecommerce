using BuildingBlocks.Extensions.API;
using BuildingBlocks.Extensions.Infrastructure;
using BuildingBlocks.Security.AntiForgery.Extensions;
using BuildingBlocks.Security.Authentication.Extensions;
using BuildingBlocks.Security.Authorization.Extensions;
using Cloudmart.Identity;
using Identity.Application;
using Identity.Infrastructure;
using Identity.Infrastructure.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

IConfiguration configuration = builder.Configuration;
IWebHostEnvironment environment = builder.Environment;

builder.Host.AddSerilogConfigurations();

builder.Services
  .AddProviderOptions(configuration)
  .AddTelemetryProviderConfiguration(configuration)
  .AddDatabaseConfigurations<ApplicationDbContext>(configuration, environment)
  .AddUnitOfWorkService<ApplicationDbContext>()
  .AddRepositories()
  .AddMassTransitConfiguration(configuration)
  .AddProviders(configuration, builder.Environment)
  .AddJwtAuthenticationWithCookie(configuration)
  .AddAuthorizationPolicies(builder.Environment)
  .AddNonHttpResilience()
  .AddStorageProviderResilience()
  .AddAntiForgeryService()
  .AddCQRSRegistration()
  .AddFluentValidationConfiguration()
  .AddServicesHealthChecks(configuration, environment)
  .AddApiServiceResources();


WebApplication app = builder.Build();

app
  .MapServicesHealthChecks(environment)
  .UseApiServiceResources(environment.ApplicationName);

await app.RunAsync();

/// <summary>
///   asasasaasas.
/// </summary>
// This is only for tests
public abstract partial class Program
{
}
