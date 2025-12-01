using System;
using System.Net.Cache;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Commands.UpdateRecordBatch;

public class UpdateRecordBatchHandler : IRequestHandler<UpdateRecordBatchRequest>
{
  private readonly IRepository<payroll_system_backend_domain.Entities.RecordBatch> _repository;

  public UpdateRecordBatchHandler(IRepository<payroll_system_backend_domain.Entities.RecordBatch> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(UpdateRecordBatchRequest request, CancellationToken cancellationToken)
  {
    var recordBatch = request.ToRecordBatch();

    await _repository.UpdateAsync(recordBatch);

    return Unit.Value;
  }
}
