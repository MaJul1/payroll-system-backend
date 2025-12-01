using System;
using Mediator;

namespace payroll_system_backend_application.Ledgers.Commands.UnarchiveRecord;

public class UnarchiveLedgerRequest : IRequest
{
  public int LedgerId { get; set; }
}
