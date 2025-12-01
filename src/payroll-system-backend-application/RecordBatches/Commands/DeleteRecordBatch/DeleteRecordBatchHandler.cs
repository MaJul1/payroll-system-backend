using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;

public class DeleteRecordBatchHandler : IRequestHandler<DeleteRecordBatchRequest>
{
  private readonly IRepository<RecordBatch> _repository;

  public DeleteRecordBatchHandler(IRepository<RecordBatch> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(DeleteRecordBatchRequest request, CancellationToken cancellationToken)
  {
    await _repository.DeleteAsync(request.RecordBatchId);

    return Unit.Value;
  }
}
