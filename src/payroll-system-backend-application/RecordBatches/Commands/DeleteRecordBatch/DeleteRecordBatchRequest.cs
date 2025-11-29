using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;

public class DeleteRecordBatchRequest : IRequest
{
  public int RecordBatchId { get; set; }
}
