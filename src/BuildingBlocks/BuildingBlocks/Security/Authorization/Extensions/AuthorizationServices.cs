using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BuildingBlocks.Security.Authorization.Extensions;

public static class AuthorizationServices
{
  public static IServiceCollection AddAuthorizationPolicies(
    this IServiceCollection services,
    IWebHostEnvironment environment)
  {
    bool isProduction = environment.IsProduction();

    services.AddAuthorization(options =>
    {
      options.DefaultPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

      options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(nameof(RoleType.Admin)));
      options.AddPolicy(Policies.CatalogManagement, policy => policy.RequireRole("Admin", "Manager", "Seller"));

      options.AddPolicy(
        Policies.VerifiedSeller,
        policy => policy.RequireRole(nameof(RoleType.Seller)).RequireClaim("email_verified", "true"));

      if (isProduction)
      {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
          .RequireAuthenticatedUser()
          .Build();
      }
    });

    return services;
  }
}
