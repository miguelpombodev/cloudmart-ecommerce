using BuildingBlocks.Extensions.API;
using BuildingBlocks.Extensions.Infrastructure;
using BuildingBlocks.Security.AntiForgery.Extensions;
using BuildingBlocks.Security.Authentication.Extensions;
using BuildingBlocks.Security.Authorization.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

IConfiguration configuration = builder.Configuration;

builder.Host.AddSerilogConfigurations();


builder.Services
  .AddTelemetryProviderConfiguration(configuration)
  .AddAntiForgeryService()
  .AddCors(options =>
  {
    options.AddPolicy("customPolicy", policy =>
    {
      policy.WithOrigins(
          "http://localhost:5173"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
  })
  .AddJwtAuthenticationWithCookie(configuration)
  .AddAuthorization(options =>
  {
    options.AddPolicy("customAuthorizationPolicy", policy => { policy.RequireAuthenticatedUser(); });
  })
  .AddReverseProxy()
  .LoadFromConfig(configuration.GetSection("ReverseProxy"));

WebApplication app = builder.Build();

app.UseRouting();

app.AddScalarConfiguration();

app.UseAntiforgery();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();
app.MapReverseProxy();

await app.RunAsync();
