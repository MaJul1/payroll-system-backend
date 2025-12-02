using System;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_application.ImmutableAdjustments;

public class ImmutableAdjustmentDTO
{
  public int Id {get; set;}
  public string Name {get; set;} = null!;
  public double Amount {get; set;}
  public AdjustmentType Type {get; set;}
}
