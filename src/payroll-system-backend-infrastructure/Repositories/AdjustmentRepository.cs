using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Repositories;

public class AdjustmentRepository : IRepository<Adjustment>
{
  private readonly ApplicationDbContext _context;
  public AdjustmentRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task AddAsync(Adjustment entity)
  {
    await _context.Adjustments.AddAsync(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(int id)
  {
    var adjustment = await _context.Adjustments.FindAsync(id);
    if (adjustment != null)
    {
      _context.Adjustments.Remove(adjustment);
      await _context.SaveChangesAsync();
    }
  }

  public async Task<bool> ExistsAsync(int id)
  {
    return await _context.Adjustments.AnyAsync(a => a.Id == id);
  }

  public async Task<IEnumerable<Adjustment>> GetAllAsNoTrackingAsync()
  {
    return await Task.FromResult(_context.Adjustments.AsNoTracking().AsEnumerable());
  }

  public async Task<IEnumerable<Adjustment>> GetAllAsync()
  {
    return await Task.FromResult(_context.Adjustments.AsEnumerable());
  }

  public async Task<Adjustment?> GetByIdAsync(int id)
  {
    var adjustment =  await _context.Adjustments.FindAsync(id);

    return adjustment;
  }

  public async Task<int> GetCountAsync()
  {
    return await _context.Adjustments.CountAsync();
  }

  public async Task UpdateAsync(Adjustment entity)
  {
    var adjusment = await _context.Adjustments.FindAsync(entity.Id);
    if (adjusment != null)
    {
      adjusment.Amount = entity.Amount;
      adjusment.Type = entity.Type;
      adjusment.Name = entity.Name;
      adjusment.PercentageByBasePay = entity.PercentageByBasePay;

      await _context.SaveChangesAsync();
    }
  }
}
