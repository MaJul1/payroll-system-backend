using System;
using payroll_system_backend_application.ImmutableAdjustments;

namespace payroll_system_backend_application.Ledgers;

public class LedgerDTO
{
  public int Id { get; set; }
  public string EmployeeId { get; set; } = null!;
  public string FullName { get; set; } = null!;
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
  public DateTime CreationDate { get; set; }
  public double TotalAdditions { get; set; }
  public double TotalDeductions { get; set; }
  public double BasePay { get; set; }
  public double GrossPay { get; set; }
  public bool IsArchived {get; set;}
  public double NetPay {get; set;}

  public ICollection<ImmutableAdjustmentDTO> Adjustments {get; set;} = null!;
}
