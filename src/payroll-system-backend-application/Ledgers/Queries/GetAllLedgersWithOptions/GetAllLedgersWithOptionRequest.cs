using System;
using Mediator;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedgersWithOption;

public class GetAllLedgersWithOptionRequest : IRequest<GetAllLedgersWithOptionResponse>
{
  public int? Page {get; set;}
  public string? Search {get; set;}
  public bool IsArchived {get; set;} = false;
}
