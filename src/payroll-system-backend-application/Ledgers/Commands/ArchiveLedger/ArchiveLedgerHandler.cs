using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers.Commands;

public class ArchiveLedgerHandler : IRequestHandler<ArchiveRecordRequest>
{
  private readonly IRepository<Ledger> _repository;
  public ArchiveLedgerHandler(IRepository<Ledger> repository)
  {
    _repository = repository;
  }
  public async ValueTask<Unit> Handle(ArchiveRecordRequest request, CancellationToken cancellationToken)
  {
    var ledger = await _repository.GetByIdAsync(request.LedgerId) 
      ?? throw new ArgumentNullException($"Ledger with ID {request.LedgerId} not found.");
    
    ledger.IsArchived = true;
    
    await _repository.UpdateAsync(ledger);
    
    return Unit.Value;
  }
}
