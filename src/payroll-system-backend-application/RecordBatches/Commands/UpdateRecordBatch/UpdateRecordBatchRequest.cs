using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Commands.UpdateRecordBatch;

public class UpdateRecordBatchRequest : IRequest
{
  public int Id { get; set; }
  public string Name { get; set; } = null!;
  public DateOnly StartDate { get; set; }
  public DateOnly EndDate { get; set; }
}
