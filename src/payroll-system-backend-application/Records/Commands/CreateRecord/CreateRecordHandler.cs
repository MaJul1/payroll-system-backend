using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Commands.CreateRecord;

public class CreateRecordHandler : IRequestHandler<CreateRecordRequest>
{
  private readonly IRepository<Record> _recordRepository;
  private readonly IRepository<RecordBatch> _recordBatchRepository;

  public CreateRecordHandler(IRepository<Record> recordRepository, IRepository<RecordBatch> recordBatchRepository)
  {
    _recordRepository = recordRepository;
    _recordBatchRepository = recordBatchRepository;
  }
  
  public async ValueTask<Unit> Handle(CreateRecordRequest request, CancellationToken cancellationToken)
  {
    if (!await _recordBatchRepository.ExistsAsync(request.RecordBatchId))
    {
      throw new Exception("RecordBatch does not exist");
    }

    var record = request.ToRecordEntity();

    await _recordRepository.AddAsync(record);
    
    return Unit.Value;
  }
}
