using System;
using System.Dynamic;

namespace payroll_system_backend_domain.Entities;

public class Ledger
{
  public int Id { get; set; }
  public string EmployeeId { get; set; } = null!;
  public string FullName { get; set; } = null!;
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
  public DateTime CreationDate { get; set; }
  public double BasePay { get; set; }
  public double GrossPay { get; set; }
  public double NetPay {get; set;}
  public bool IsArchived {get; set;}
  public ICollection<ImmutableAdjustment> ImmutableAdjustments {get; set;} = null!;
}
