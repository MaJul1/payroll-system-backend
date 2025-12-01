using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Ledgers.Queries.GetAllLedgersNoOption;

public class GetAllLedgersNoOptionHandler : IRequestHandler<GetAllLedgersNoOptionRequest, GetAllLedgersNoOptionResponse>
{
  private readonly IRepository<Ledger> _repository;
  public GetAllLedgersNoOptionHandler(IRepository<Ledger> repository)
  {
    _repository = repository;
  }
  public async ValueTask<GetAllLedgersNoOptionResponse> Handle(GetAllLedgersNoOptionRequest request, CancellationToken cancellationToken)
  {
    var ledgers = await _repository.GetAllAsNoTrackingAsync();

    var dto = ledgers
      .Select(l => l.ToDTO())
      .OrderByDescending(l => l.Id)
      .ToArray();
    
    return new GetAllLedgersNoOptionResponse
    {
      Ledgers = dto
    };
  }
}
