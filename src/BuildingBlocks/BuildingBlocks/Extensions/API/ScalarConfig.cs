using BuildingBlocks.Abstractions;
using BuildingBlocks.Context;
using BuildingBlocks.Middlewares;
using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;

namespace BuildingBlocks.Extensions.API;

public static class ScalarConfig
{
  /// <summary>
  /// Implements Scalar configuration in application to access endpoints by Scalars page
  /// </summary>
  /// <param name="app">microservice's <c>WebApplication</c> instance</param>
  /// <returns><c>WebApplication</c> instance</returns>
  public static WebApplication AddScalarConfiguration(this WebApplication app)
  {
    bool isEnv = app.Environment.IsDevelopment();

    if (!isEnv)
    {
      return app;
    }

    app.MapOpenApi();

    app.MapScalarApiReference(option =>
    {
      option.Title = app.Environment.ApplicationName;
      option.Theme = ScalarTheme.BluePlanet;
      option.DarkMode = true;
    }).AllowAnonymous();

    return app;
  }

  /// <summary>
  /// Add the pipelines for routing, OpenApi, Carter library and also HttpContextAccessor to reach requests context
  /// </summary>
  /// <param name="services">microservice's <c>IServiceCollection</c> instance</param>
  /// <returns><c>IServiceCollection</c> instance</returns>
  public static IServiceCollection AddApiServiceResources(this IServiceCollection services)
  {
    services.AddRouting();
    services.AddOpenApi();
    services.AddCarter();
    services.AddHttpContextAccessor();

    services.AddTransient<GlobalExceptionHandlerMiddleware>();
    services.AddScoped<ICurrentUser, CurrentUser>();

    return services;
  }

  /// <summary>
  /// Apply the pipelines for routing, OpenApi, Carter library and also HttpContextAccessor to reach requests context
  ///
  /// <remarks>WARNING: Configuration method <c>AddEndpointsServiceResources</c> must be called before this methods</remarks>
  /// </summary>
  /// <param name="app">microservice's <c>WebApplication</c> instance</param>
  /// <param name="applicationName">Application's name</param>
  /// <returns><c>WebApplication</c> instance</returns>
  public static WebApplication UseApiServiceResources(this WebApplication app, string applicationName)
  {
    applicationName = applicationName.ToLowerInvariant().Split(".").AsEnumerable().First();

    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<LogEnrichmentMiddleware>();

    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.AddScalarConfiguration();

    app.UseAntiforgery();

    app.UseHttpsRedirection();

    app.MapGroup($"/api/v1/{applicationName.ToLowerInvariant()}").MapCarter();

    return app;
  }
}
