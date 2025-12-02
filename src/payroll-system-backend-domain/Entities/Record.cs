using System;

namespace payroll_system_backend_domain.Entities;

public class Record
{
  public int Id { get; set; }
  public string EmployeeId { get; set; } = null!;
  public string FullName { get; set; } = null!;
  public double HoursGarnered { get; set; }
  public double Late { get; set; }
  public double Overtime { get; set; }
  public double HourlyRate { get; set; }
  public double Holiday { get; set; }

  public RecordBatch RecordBatch { get; set; } = null!;
  public int RecordBatchId { get; set; }

  public ICollection<Adjustment> Adjustments { get; set; } = null!;
}
