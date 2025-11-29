using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;

public class CreateRecordBatchRequest : IRequest
{
  public string Name { get; set; } = null!;
  public DateOnly StartDate { get; set; }
  public DateOnly EndDate { get; set; }
}
