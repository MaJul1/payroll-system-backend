using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Query.GetRecordsByBatchId;

public class GetRecordsByBatchIdHandler : IRequestHandler<GetRecordsByBatchIdRequest, GetRecordsByBatchIdResponse>
{
  private readonly IRepository<RecordBatch> _repository;

  public GetRecordsByBatchIdHandler(IRepository<RecordBatch> repository)
  {
    _repository = repository;
  }

  public async ValueTask<GetRecordsByBatchIdResponse> Handle(GetRecordsByBatchIdRequest request, CancellationToken cancellationToken)
  {
    var recordBatch = await _repository.GetByIdAsync(request.BatchId) 
    ?? throw new ArgumentNullException($"RecordBatch with an id {request.BatchId} not found");

    var records = recordBatch.Records;

    var filteredRecords = records
      .Where(r => string.IsNullOrEmpty(request.Search) 
      || r.FullName.Contains(request.Search, StringComparison.OrdinalIgnoreCase) 
      || r.EmployeeId.Contains(request.Search, StringComparison.OrdinalIgnoreCase));
    
    int totalRecords = filteredRecords.Count();

    var paginatedRecords = filteredRecords
      .Skip(((request.PageNumber ?? 1) - 1) * 20)
      .Take(20);
    
    var recordDTOs = paginatedRecords
      .Select(r => r.ToRecordDTO())
      .OrderByDescending(r => r.Id);

    return new GetRecordsByBatchIdResponse
    {
      Records = recordDTOs,
      TotalPages = (int)Math.Ceiling((double)totalRecords / 20),
      CurrentPage = request.PageNumber ?? 1
    };
  }
}
