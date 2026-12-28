using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Security.AntiForgery.Extensions;

public static class AntiForgeryServices
{
  public static IServiceCollection AddAntiForgeryService(this IServiceCollection services)
  {
    services.AddAntiforgery(options => { options.HeaderName = "X-CSRF-TOKEN"; });

    return services;
  }
}
