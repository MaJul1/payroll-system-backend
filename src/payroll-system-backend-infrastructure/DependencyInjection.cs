using System;
using Azure.Identity;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_application.Ledgers;
using payroll_system_backend_application.Records;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;
using payroll_system_backend_infrastructure.Repositories;
using payroll_system_backend_infrastructure.Services;

namespace payroll_system_backend_infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  { 
    services.AddScoped<IRepository<Record>, RecordRepository>();
    services.AddScoped<IRepository<Ledger>, LedgerRepository>();
    services.AddScoped<IRepository<Adjustment>, AdjustmentRepository>();
    services.AddScoped<ILedgerService, LedgerService>();
    services.AddScoped<IRepository<ImmutableAdjustment>, ImmutableAdjustmentRepository>();
    services.AddScoped<IRecordService, RecordService>();

    services.AddDbContext<ApplicationDbContext>(context =>
    {
      context.UseAzureSql(configuration["SQLConnectionString"]!);
    });

    return services;
  }
}
