using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Adjustments.Queries.GetAllAdjustments;

public class GetAllAdjustmentsHandler : IRequestHandler<GetAllAdjustmentsRequest, GetAllAdjustmentsResponse>
{
  private readonly IRepository<Adjustment> _repository;
  public GetAllAdjustmentsHandler (IRepository<Adjustment> repository)
  {
    _repository = repository;
  }

  public async ValueTask<GetAllAdjustmentsResponse> Handle(GetAllAdjustmentsRequest request, CancellationToken cancellationToken)
  {
    var adjustments = await _repository.GetAllAsNoTrackingAsync();

    var dto = adjustments
      .Select(a => a.ToDTO())
      .OrderByDescending(d => d.Id);

    return new GetAllAdjustmentsResponse
    {
      Adjustments = dto
    };
  }
}
