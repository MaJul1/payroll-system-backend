using System;
using System.ComponentModel.DataAnnotations;

namespace payroll_system_backend_domain.Entities;

public class Record
{
  [Key]
  public int Id { get; set; }
  public string EmployeeId { get; set; } = string.Empty;
  public string FullName { get; set; } = string.Empty;
  public double HoursGarnered { get; set; }
  public double Late { get; set; }
  public double Overtime { get; set; }
  public double HourlyRate { get; set; }
  public double Holiday { get; set; }

  public int RecordBatchId { get; set; }

  public ICollection<Adjustment> Adjustments { get; set; } = null!;
}
