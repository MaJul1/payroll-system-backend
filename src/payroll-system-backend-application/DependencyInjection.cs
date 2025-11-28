using System;
using Microsoft.Extensions.DependencyInjection;

namespace payroll_system_backend_application;

public static class DependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    services.AddMediator(options =>
    {
      options.ServiceLifetime = ServiceLifetime.Scoped;
    });

    return services;
  }
}
