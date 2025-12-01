using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Queries.GetAllRecordBatch;

public class GetAllRecordBatchHandler : IRequestHandler<GetAllRecordBatchRequest, GetAllRecordBatchResponse>
{
  private readonly IRepository<RecordBatch> _repository;

  public GetAllRecordBatchHandler(IRepository<RecordBatch> repository)
  {
    _repository = repository;
  }

  public async ValueTask<GetAllRecordBatchResponse> Handle(GetAllRecordBatchRequest request, CancellationToken cancellationToken)
  {
    if (await _repository.GetCountAsync() == 0)
    {
      return new GetAllRecordBatchResponse
      {
        EarliestYear = DateTime.Now.Year,
        OldestYear = DateTime.Now.Year,
        CurrentPage = 1,
        MaximumPage = 1,
        Record = []
      };
    }

    var recordBatches = await _repository.GetAllAsNoTrackingAsync();

    int oldestYearCreated = GetOldestYearCreated(recordBatches);
    int earliestYearCreated = GetEarliestYearCreated(recordBatches);

    var filteredRecordBatches = recordBatches
      .Where(rb => request.Year == null || rb.DateCreated.Year == request.Year || request.Year == 0)
      .Where(rb => string.IsNullOrEmpty(request.Search) || rb.Name.Contains(request.Search, StringComparison.OrdinalIgnoreCase));
    
    int pageSize = 20;
    int maximumPage = (int)Math.Ceiling((double)filteredRecordBatches.Count() / pageSize);
    int currentPage = request.PageNumber ?? 1;

    var pagedRecordBatches = filteredRecordBatches
      .Skip((currentPage - 1) * pageSize)
      .Take(pageSize)
      .ToList();
    
    var dtos = pagedRecordBatches
      .Select(rb => rb.ToRecordBatchDTO())
      .OrderBy(s => s.Status)
      .OrderByDescending(d => d.Id);

    return new GetAllRecordBatchResponse
    {
      EarliestYear = earliestYearCreated,
      OldestYear = oldestYearCreated,
      CurrentPage = currentPage,
      MaximumPage = maximumPage,
      Record = dtos
    };
  }

  private static int GetEarliestYearCreated(IEnumerable<RecordBatch> recordBatches)
  {
    var year = recordBatches.Max(r => r.DateCreated);

    return year.Year;
  }

  private static int GetOldestYearCreated(IEnumerable<RecordBatch> recordBatches)
  {
    var year = recordBatches.Min(r => r.DateCreated);

    return year.Year;
  }
}
