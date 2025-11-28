using System;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_application.Adjustments;

public class AdjustmentDTO
{
  public int Id { get; set; }
  public string Name {get; set; } = null!;
  public AdjustmentType Type { get; set; }
  public double Amount { get; set; }
  public double PercentageByBasePay { get; set; }
}
