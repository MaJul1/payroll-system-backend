using System;

namespace payroll_system_backend_application.Records;

public class RecordDTO
{
  public int Id { get; set; }
  public string EmployeeId { get; set; } = null!;
  public string FullName { get; set; } = null!;
  public double HoursGarnered { get; set; }
  public double Late { get; set; }
  public double Overtime { get; set; }
  public double HourlyRate { get; set; }
  public double Holiday {get; set;}
  public int[] AdjustmentsId {get; set;} = null!;
}
