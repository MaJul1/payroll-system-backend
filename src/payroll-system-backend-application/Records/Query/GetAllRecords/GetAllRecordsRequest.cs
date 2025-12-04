using System;
using Mediator;

namespace payroll_system_backend_application.Records.Query.GetAllRecords;

public class GetAllRecordsRequest : IRequest<GetAllRecordsResponse>
{
  public string? Search {get; set;} = null!;
  public int? PageNumber {get; set;}
}
