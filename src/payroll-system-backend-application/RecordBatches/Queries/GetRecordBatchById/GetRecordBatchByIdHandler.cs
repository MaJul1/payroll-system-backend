using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Queries.GetRecordBatchById;

public class GetRecordBatchByIdHandler : IRequestHandler<GetRecordBatchByIdRequest, RecordBatchDTO>
{
  private readonly IRepository<RecordBatch> _repository;

  public GetRecordBatchByIdHandler(IRepository<RecordBatch> repository)
  {
    _repository = repository;
  }

  public async ValueTask<RecordBatchDTO> Handle(GetRecordBatchByIdRequest request, CancellationToken cancellationToken)
  {
    var recordBatch = await _repository.GetByIdAsync(request.RecordBatchId)
      ?? throw new ArgumentNullException($"Unable to find record batch with an ID of {request.RecordBatchId}");

    return recordBatch.ToRecordBatchDTO();
  }
}
