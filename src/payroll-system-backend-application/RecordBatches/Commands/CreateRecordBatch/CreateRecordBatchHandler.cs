using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Commands.RecordBatch;

public class CreateRecordBatchHandler : IRequestHandler<CreateRecordBatchRequest>
{
  private readonly IRepository<payroll_system_backend_domain.Entities.RecordBatch> _repository;

  public CreateRecordBatchHandler(IRepository<payroll_system_backend_domain.Entities.RecordBatch> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(CreateRecordBatchRequest request, CancellationToken cancellationToken)
  {
    var recordBatch = request.ToRecordBatch();

    await _repository.AddAsync(recordBatch);

    return Unit.Value;
  }
}
