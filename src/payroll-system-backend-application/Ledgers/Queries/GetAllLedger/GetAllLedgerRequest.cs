using System;
using Mediator;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedger;

public class GetAllLedgerRequest : IRequest
{
  public int Page {get; set;}
  public string Search {get; set;} = null!;
  public string SortBy {get; set;} = null!;
  public bool SortDescending {get; set;}
}
