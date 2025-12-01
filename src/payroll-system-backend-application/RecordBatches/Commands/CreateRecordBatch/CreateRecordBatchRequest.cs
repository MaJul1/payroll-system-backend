using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;

public class CreateRecordBatchRequest : IRequest
{
  public string Name { get; set; } = null!;
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
}
