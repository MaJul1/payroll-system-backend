using System;
using payroll_system_backend_application.ImmutableAdjustments;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers;

public static class LedgerMapper
{
  public static LedgerDTO ToDTO(this Ledger ledger, double totalAdditions, double totalDeductions)
  {
    return new LedgerDTO
    {
      Id = ledger.Id,
      EmployeeId = ledger.EmployeeId,
      FullName = ledger.FullName,
      StartDate = ledger.StartDate,
      EndDate = ledger.EndDate,
      CreationDate = ledger.CreationDate,
      GrossPay = ledger.GrossPay,
      IsArchived = ledger.IsArchived,
      NetPay = ledger.NetPay,
      TotalAdditions = totalAdditions,
      TotalDeductions = totalDeductions,
      BasePay = ledger.BasePay,
      Adjustments = [.. ledger.ImmutableAdjustments.Select(adj => adj.ToDTO())]
    };
  }
}
