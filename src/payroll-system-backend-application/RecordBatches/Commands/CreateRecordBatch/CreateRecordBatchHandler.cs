using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Commands.CreateRecordBatch;

public class CreateRecordBatchHandler : IRequestHandler<CreateRecordBatchRequest>
{
  private readonly IRepository<RecordBatch> _repository;

  public CreateRecordBatchHandler(IRepository<RecordBatch> repository)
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
