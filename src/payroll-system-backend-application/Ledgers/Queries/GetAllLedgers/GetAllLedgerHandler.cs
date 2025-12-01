using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedgers;

public class GetAllLedgersHandler : IRequestHandler<GetAllLedgersRequest, GetAllLedgersResponse>
{
  private readonly IRepository<Ledger> _repository;
  public GetAllLedgersHandler(IRepository<Ledger> repository)
  {
    _repository = repository;
  }

  async ValueTask<GetAllLedgersResponse> IRequestHandler<GetAllLedgersRequest, GetAllLedgersResponse>.Handle(GetAllLedgersRequest request, CancellationToken cancellationToken)
  {
    var ledgers = await _repository.GetAllAsNoTrackingAsync();

    var filteredLedgers = ledgers.Where(l =>
      string.IsNullOrEmpty(request.Search) ||
      l.FullName.Contains(request.Search, StringComparison.OrdinalIgnoreCase) ||
      l.EmployeeId.Contains(request.Search, StringComparison.OrdinalIgnoreCase) ||
      l.Id.ToString().Contains(request.Search)
    )
    .Where(l => l.IsArchived == request.IsArchived)
    .OrderBy(r => r.CreationDate);

    var paginatedLedgers = filteredLedgers
    .Skip(((request.Page ?? 1) - 1) * 20)
    .Take(20);

    var dto = paginatedLedgers
      .Select(l => l.ToDTO())
      .OrderByDescending(l => l.Id);
    int totalCount = filteredLedgers.Count();

    return new GetAllLedgersResponse
    {
      Ledgers = dto,
      TotalCount = totalCount,
      TotalPages = (int)Math.Ceiling((double)totalCount / 20),
      CurrentPage = request.Page ?? 1,
      PageSize = 20
    };
  }
}
