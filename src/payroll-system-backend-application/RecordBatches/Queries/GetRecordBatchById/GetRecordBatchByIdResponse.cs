using System;

namespace payroll_system_backend_application.RecordBatches.Queries.GetRecordBatchById;

public class GetRecordBatchByIdResponse
{
  public RecordBatchDTO Dto {get; set;} = null!;
  public int RecordCount {get; set;}
}
