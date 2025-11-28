using System;
using payroll_system_backend_application.Adjustments.Commands;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_application.Adjustments;

public static class AdjustmentMapper
{
  public static Adjustment ToAdjustment(this CreateAdjustmentRequest request)
  {
    Adjustment adjustment = new()
    {
      Name = request.Name,
      Type = request.Type,
      Amount = request.Amount,
      PercentageByBasePay = request.PercentageByBasePay
    };

    return adjustment;
  }
}
