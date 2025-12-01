using System;
using Mediator;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_application.RecordBatches.Commands.UpdateRecordBatch;

public class UpdateRecordBatchRequest : IRequest
{
  public int Id { get; set; }
  public string Name { get; set; } = null!;
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
  public RecordBatchStatusType Status { get; set; }
}
