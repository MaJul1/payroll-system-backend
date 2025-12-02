using System;
using System.ComponentModel.DataAnnotations;
using Mediator;

namespace payroll_system_backend_application.Records.Commands.CreateRecord;

public class CreateRecordRequest : IRequest
{
  public string EmployeeId { get; set; } = null!;
  public string FullName { get; set; } = null!;
  public double HoursGarnered { get; set; }
  public double Late { get; set; }
  public double Overtime { get; set; }
  public double Holiday { get; set; }
  public double HourlyRate { get; set; }
  
  [Required]
  public int RecordBatchId { get; set; }
  public int[] AdjustmentId {get; set;} = null!;
}
