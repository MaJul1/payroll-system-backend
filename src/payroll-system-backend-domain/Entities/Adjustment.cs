using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_domain.Entities;

public class Adjustment
{
  public int Id { get; set; }
  public string Name {get; set; } = null!;
  public AdjustmentType Type { get; set; }
  public double Amount { get; set; }
  public double PercentageByBasePay { get; set; }

  public ICollection<Record> Records { get; set; } = null!;
}
