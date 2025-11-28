using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedger;

public class GetAllLedgerHandler : IRequestHandler<GetAllLedgerRequest, GetAllLedgerResponse>
{
  private readonly IRepository<Ledger> _repository;
  public GetAllLedgerHandler(IRepository<Ledger> repository)
  {
    _repository = repository;
  }

  async ValueTask<GetAllLedgerResponse> IRequestHandler<GetAllLedgerRequest, GetAllLedgerResponse>.Handle(GetAllLedgerRequest request, CancellationToken cancellationToken)
  {
    var ledgers = await _repository.GetAllAsNoQueryAsync();
    int totalCount = await _repository.GetCountAsync();

    var filteredLedgers = ledgers.Where(l =>
      string.IsNullOrEmpty(request.Search) ||
      l.FullName.Contains(request.Search, StringComparison.OrdinalIgnoreCase) ||
      l.EmployeeId.Contains(request.Search, StringComparison.OrdinalIgnoreCase) ||
      l.Id.ToString().Contains(request.Search)
    )
    .OrderBy(r => r.CreationDate)
    .Skip((request.Page ?? 1 - 1) * 20)
    .Take(20);

    var dto = filteredLedgers.Select(l => l.ToDTO());

    return new GetAllLedgerResponse
    {
      Ledgers = dto,
      TotalCount = totalCount,
      TotalPages = (int)Math.Ceiling((double)totalCount / 20),
      CurrentPage = request.Page ?? 1,
      PageSize = 20
    };
  }
}
