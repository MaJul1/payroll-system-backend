using System;
using Mediator;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedgers;

public class GetAllLedgersRequest : IRequest<GetAllLedgersResponse>
{
  public int? Page {get; set;}
  public string? Search {get; set;}
  public bool IsArchived {get; set;} = false;
}
