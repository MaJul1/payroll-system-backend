using System;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers;

public static class LedgerMapper
{
  public static LedgerDTO ToDTO(this Ledger ledger)
  {
    return new LedgerDTO
    {
      Id = ledger.Id,
      EmployeeId = ledger.EmployeeId,
      FullName = ledger.FullName,
      StartDate = ledger.StartDate,
      EndDate = ledger.EndDate,
      CreationDate = ledger.CreationDate,
      Deductions = ledger.Deductions,
      Additions = ledger.Additions,
      GrossPay = ledger.GrossPay,
      IsArchived = ledger.IsArchived,
      NetPay = ledger.NetPay
    };
  }
}
