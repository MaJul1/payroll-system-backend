using System;
using Mediator;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedger;

public class GetAllLedgerHandler : IRequestHandler<GetAllLedgerRequest>
{
  public ValueTask<Unit> Handle(GetAllLedgerRequest request, CancellationToken cancellationToken)
  {
    throw new NotImplementedException();
  }
}
