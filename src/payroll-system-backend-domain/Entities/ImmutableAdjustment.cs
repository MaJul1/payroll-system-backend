using System;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_domain.Entities;

public class ImmutableAdjustment
{
  public int Id {get; set;}
  public string Name {get; set;} = null!;
  public double Amount {get; set;}
  public AdjustmentType AdjustmentType {get; set;}

  public int LedgerId {get; set;}
  public Ledger Ledger {get; set;} = null!;
}
