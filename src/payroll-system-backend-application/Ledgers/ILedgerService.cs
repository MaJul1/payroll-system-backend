using System;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers;

public interface ILedgerService
{
  Task AddLedgersAsync(IEnumerable<Ledger> ledgers);
}
