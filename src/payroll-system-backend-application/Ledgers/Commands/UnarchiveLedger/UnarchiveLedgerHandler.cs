using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_application.Ledgers.Commands.UnarchiveRecord;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers.Commands.UnarchiveLedger;

public class UnarchiveLedgerHandler : IRequestHandler<UnarchiveLedgerRequest>
{
  private IRepository<Ledger> _repository;
  public UnarchiveLedgerHandler(IRepository<Ledger> repository)
  {
    _repository = repository;
  }
  public async ValueTask<Unit> Handle(UnarchiveLedgerRequest request, CancellationToken cancellationToken)
  {
    var ledger = await  _repository.GetByIdAsync(request.LedgerId);
    
    if (ledger != null) 
    {
      ledger.IsArchived = false;
      await _repository.UpdateAsync(ledger);
    }

    return Unit.Value;
  }
}
