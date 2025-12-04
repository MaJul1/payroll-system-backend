using System;
using Mediator;

namespace payroll_system_backend_application.Records.Commands.AddRecord;

public class AddRecordRequest : IRequest
{
  public string EmployeeId { get; set; } = null!;
  public string FullName { get; set; } = null!;
  public double HourlyRate { get; set; }
  public Attendance[] Attendance { get; set; } = null!;
}

public class Attendance
{
  public double HoursGarnered { get; set; }
  public int Late { get; set; }
  public int Overtime { get; set; }
  public int Holiday { get; set; }
}
