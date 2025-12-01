using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Commands.UpdateRecord;

public class UpdateRecordHandler : IRequestHandler<UpdateRecordRequest>
{
  private IRepository<Record> _repository;
  private IRepository<Adjustment> _adjustmentRepository;

  public UpdateRecordHandler(IRepository<Record> repository, IRepository<Adjustment> adjustmentRepository)
  {
    _repository = repository;
    _adjustmentRepository = adjustmentRepository;
  }

  public async ValueTask<Unit> Handle(UpdateRecordRequest request, CancellationToken cancellationToken)
  {
    var record = request.ToRecord();

    List<Adjustment> adjustments = [];
    foreach (var adjustmentId in request.AdjustmentId)
    {
      var adjustment = await _adjustmentRepository.GetByIdAsync(adjustmentId);
      if (adjustment == null)
      {
        throw new Exception($"Adjustment with ID {adjustmentId} does not exist");
      }
      adjustments.Add(adjustment);
    }
    
    record.Adjustments = adjustments;

    await _repository.UpdateAsync(record);

    return Unit.Value;
  }
}
