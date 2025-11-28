using System;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedger;

public class GetAllLedgerResponse
{
  public IEnumerable<LedgerDTO> Ledgers { get; set; } = null!;
  public int TotalCount { get; set; }
  public int TotalPages { get; set; }
  public int CurrentPage { get; set; }
  public int PageSize { get; set; }
}
