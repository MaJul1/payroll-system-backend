using System;
using payroll_system_backend_application.Ledgers;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Services;

public class LedgerService : ILedgerService
{
  public ApplicationDbContext _context;

  public LedgerService(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task AddLedgersAsync(IEnumerable<Ledger> ledgers)
  {
    await _context.Ledgers.AddRangeAsync(ledgers);
    await _context.SaveChangesAsync();
  }
}
