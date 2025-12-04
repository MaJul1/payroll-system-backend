using System;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.ImmutableAdjustments;

public static class ImmutableAdjustmentMapper
{
  public static ImmutableAdjustmentDTO ToDTO(this ImmutableAdjustment immutableAdjustment)
  {
    return new ImmutableAdjustmentDTO
    {
      Id = immutableAdjustment.Id,
      Name = immutableAdjustment.Name,
      Amount = immutableAdjustment.Amount,
      Type = immutableAdjustment.AdjustmentType
    };
  }
}
