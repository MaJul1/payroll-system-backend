using System;
using payroll_system_backend_application.ImmutableAdjustments;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_domain.Enums;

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
      GrossPay = ledger.GrossPay,
      IsArchived = ledger.IsArchived,
      NetPay = ledger.NetPay,
      TotalAdditions = ledger.ImmutableAdjustments
        .Where(adj => adj.AdjustmentType == AdjustmentType.ADDITIONS)
        .Sum(adj => adj.Amount),
      TotalDeductions = ledger.ImmutableAdjustments
        .Where(adj => adj.AdjustmentType == AdjustmentType.DEDUCTIONS)
        .Sum(adj => adj.Amount),
      BasePay = ledger.BasePay,
      Adjustments = [.. ledger.ImmutableAdjustments.Select(adj => adj.ToDTO())]
    };
  }
}
