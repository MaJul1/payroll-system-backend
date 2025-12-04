using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Records;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Services;

public class RecordService : IRecordService
{
  private readonly ApplicationDbContext _context;
  public RecordService(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task DeleteRecordRangeAsync(int[] ids)
  {
    await _context.Records
      .Where(r => ids.Contains(r.Id))
      .ExecuteDeleteAsync();
  }
}
