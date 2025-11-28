using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedgersWithOption;

public class GetAllLedgersWithOptionHandler : IRequestHandler<GetAllLedgersWithOptionRequest, GetAllLedgersWithOptionResponse>
{
  private readonly IRepository<Ledger> _repository;
  public GetAllLedgersWithOptionHandler(IRepository<Ledger> repository)
  {
    _repository = repository;
  }

  async ValueTask<GetAllLedgersWithOptionResponse> IRequestHandler<GetAllLedgersWithOptionRequest, GetAllLedgersWithOptionResponse>.Handle(GetAllLedgersWithOptionRequest request, CancellationToken cancellationToken)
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

    var dto = paginatedLedgers.Select(l => l.ToDTO());
    int totalCount = filteredLedgers.Count();

    return new GetAllLedgersWithOptionResponse
    {
      Ledgers = dto,
      TotalCount = totalCount,
      TotalPages = (int)Math.Ceiling((double)totalCount / 20),
      CurrentPage = request.Page ?? 1,
      PageSize = 20
    };
  }
}
