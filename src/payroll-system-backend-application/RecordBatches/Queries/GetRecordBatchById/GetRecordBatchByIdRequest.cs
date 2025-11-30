using System;
using Mediator;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Queries.GetRecordBatchById;

public class GetRecordBatchByIdRequest : IRequest<RecordBatchDTO>
{
  public int RecordBatchId {get; set;}
}
