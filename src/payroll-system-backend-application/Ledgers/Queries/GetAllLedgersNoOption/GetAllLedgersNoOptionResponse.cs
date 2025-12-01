using System;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedgersNoOption;

public class GetAllLedgersNoOptionResponse
{
  public LedgerDTO[] Ledgers {get; set;} = null!;
}
