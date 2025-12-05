using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Query.GetAllRecords;

public class GetAllRecordsHandler : IRequestHandler<GetAllRecordsRequest, GetAllRecordsResponse>
{
  private IRepository<Record> _recordRepository;

  public GetAllRecordsHandler(IRepository<Record> recordRepository)
  {
    _recordRepository = recordRepository;
  }

  public async ValueTask<GetAllRecordsResponse> Handle(GetAllRecordsRequest request, CancellationToken cancellationToken)
  {
    var records = await _recordRepository.GetAllAsync();

    records = records.Where(r => string.IsNullOrEmpty(request.Search) 
      ||  r.EmployeeId.Contains(request.Search, StringComparison.OrdinalIgnoreCase)
      || r.FullName.Contains(request.Search, StringComparison.OrdinalIgnoreCase));

    int pageSize = 20;
    int totalPage = (int)Math.Ceiling((double)records.Count() / pageSize);

    records = records
      .Skip(((request.PageNumber ?? 1) - 1) * pageSize)
      .Take(pageSize);

    var recordDTOs = records.Select(r => r.ToRecordDTO());

    var response = new GetAllRecordsResponse
    {
      TotalPages = totalPage,
      CurrentPage = request.PageNumber ?? 1,
      Records = recordDTOs
    };

    return response;
  }
}
