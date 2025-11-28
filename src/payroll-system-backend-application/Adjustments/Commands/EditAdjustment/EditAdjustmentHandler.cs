using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Adjustments.Commands.EditAdjustment;

public class EditAdjustmentHandler : IRequestHandler<EditAdjustmentRequest>
{
  private readonly IRepository<Adjustment> _repository;
  public EditAdjustmentHandler (IRepository<Adjustment> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(EditAdjustmentRequest request, CancellationToken cancellationToken)
  {
    var adjustment = request.ToAdjustment();

    await  _repository.UpdateAsync(adjustment);

    return Unit.Value;
  }
}
