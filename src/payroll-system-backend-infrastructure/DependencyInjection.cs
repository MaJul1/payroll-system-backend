using System;
using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  { 
    services.AddDbContext<ApplicationDbContext>(context =>
    {
      context.UseAzureSql(configuration["SQLConnectionString"]!);
    });

    return services;
  }
}
