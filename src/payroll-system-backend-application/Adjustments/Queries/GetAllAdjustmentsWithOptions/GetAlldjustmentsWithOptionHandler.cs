using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Adjustments.Queries.GetAllAdjustmentsWithOptions;

public class GetAlldjustmentsWithOptionsHandler : IRequestHandler<GetAllAdjustmentsWithOptionsRequest, GetAllAdjustmentsWithOptionsResponse>
{
  private readonly IRepository<Adjustment> _repository;
  public GetAlldjustmentsWithOptionsHandler (IRepository<Adjustment> repository)
  {
    _repository = repository;
  }
  public async ValueTask<GetAllAdjustmentsWithOptionsResponse> Handle(GetAllAdjustmentsWithOptionsRequest request, CancellationToken cancellationToken)
  {
    var adjustments = await _repository.GetAllAsNoTrackingAsync();
    
    var filteredAdjustments = adjustments
      .Where(a => string.IsNullOrEmpty(request.Search) ||
        a.Name.Contains(request.Search, StringComparison.OrdinalIgnoreCase) ||
        a.Id.ToString().Contains(request.Search))
        .OrderBy(a => a.Id);

      var paginatedAdjustments = filteredAdjustments
        .Skip(((request.PageNumber ?? 1) - 1) * 20)
        .Take(20);

      
      var dto = paginatedAdjustments
        .Select(a => a.ToDTO())
        .OrderByDescending(a => a.Id);

      return new GetAllAdjustmentsWithOptionsResponse
      {
        Adjustments = dto,
        PageNumber = request.PageNumber ?? 1,
        TotalPage = (int)Math.Ceiling((double)filteredAdjustments.Count() / 20)
      };
  }
}
