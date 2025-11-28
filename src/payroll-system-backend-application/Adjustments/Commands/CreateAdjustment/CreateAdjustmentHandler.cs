using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Adjustments.Commands.CreateAdjustment
{
  public class CreateAdjustmentHandler : IRequestHandler<CreateAdjustmentRequest>
  {
    private readonly IRepository<Adjustment> _repository;
    public CreateAdjustmentHandler (IRepository<Adjustment> repository)
    {
      _repository = repository;
    }

    public async ValueTask<Unit> Handle(CreateAdjustmentRequest request, CancellationToken cancellationToken)
    {
      var adjustment = request.ToAdjustment();

      await _repository.AddAsync(adjustment);

      return Unit.Value;
    }
  }
}
