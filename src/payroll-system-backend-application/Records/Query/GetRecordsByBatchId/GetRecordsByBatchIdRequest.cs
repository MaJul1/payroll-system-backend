using System;
using Mediator;

namespace payroll_system_backend_application.Records.Query.GetRecordsByBatchId;

public class GetRecordsByBatchIdRequest : IRequest<GetRecordsByBatchIdResponse>
{
  public int BatchId { get; set; }
  public int? PageNumber { get; set; }
  public string? Search {get; set;} = null!;
}
