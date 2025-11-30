using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Queries.GetRecordBatchById;

public class GetRecordBatchByIdRequest : IRequest<GetRecordBatchByIdResponse>
{
  public int RecordBatchId {get; set;}
}
