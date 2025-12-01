using System;
using payroll_system_backend_application.Adjustments.Commands;
using payroll_system_backend_application.Adjustments.Commands.EditAdjustment;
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

  public static AdjustmentDTO ToDTO(this Adjustment adjustment)
  {
    AdjustmentDTO dto = new()
    {
      Id = adjustment.Id,
      Name = adjustment.Name,
      Type = adjustment.Type,
      Amount = adjustment.Amount,
      PercentageByBasePay = adjustment.PercentageByBasePay
    };

    return dto;
  }

  public static Adjustment ToAdjustment(this EditAdjustmentRequest request)
  {
    var adjustment = new Adjustment
    {
      Id = request.Id,
      Name = request.Name,
      Type = request.Type,
      Amount = request.Amount,
      PercentageByBasePay = request.PercentageByBasePay
    };

    return adjustment;
  }
}
