using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Queries.GetAllRecordBatch;

public class GetAllRecordBatchRequest : IRequest
{
  public int PageNumber { get; set; }
  public string Search {get; set;} = null!;
  public int Year {get; set;}
}
