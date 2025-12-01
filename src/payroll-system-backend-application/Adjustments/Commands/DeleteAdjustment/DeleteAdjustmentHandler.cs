using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Adjustments.Commands.DeleteAdjustment;

public class DeleteAdjustmentHandler : IRequestHandler<DeleteAdjustmentRequest>
{
  private readonly IRepository<Adjustment> _repository;
  public DeleteAdjustmentHandler(IRepository<Adjustment> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(DeleteAdjustmentRequest request, CancellationToken cancellationToken)
  {
    await _repository.DeleteAsync(request.Id);
    
    return Unit.Value;
  }
}
