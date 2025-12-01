using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Commands.CreateRecord;

public class CreateRecordHandler : IRequestHandler<CreateRecordRequest>
{
  private readonly IRepository<Record> _recordRepository;
  private readonly IRepository<RecordBatch> _recordBatchRepository;
  private readonly IRepository<Adjustment> _adjustmentRepository;

  public CreateRecordHandler(IRepository<Record> recordRepository, IRepository<RecordBatch> recordBatchRepository, IRepository<Adjustment> adjustmentRepository)
  {
    _recordRepository = recordRepository;
    _recordBatchRepository = recordBatchRepository;
    _adjustmentRepository = adjustmentRepository;
  }
  
  public async ValueTask<Unit> Handle(CreateRecordRequest request, CancellationToken cancellationToken)
  {
    if (!await _recordBatchRepository.ExistsAsync(request.RecordBatchId))
    {
      throw new Exception("RecordBatch does not exist");
    }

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

    var record = request.ToRecord();
    record.Adjustments = adjustments;

    await _recordRepository.AddAsync(record);

    return Unit.Value;
  }
}
