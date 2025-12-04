using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Repositories;

public class ImmutableAdjustmentRepository : IRepository<ImmutableAdjustment>
{
  private readonly ApplicationDbContext _context;
  public ImmutableAdjustmentRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task AddAsync(ImmutableAdjustment entity)
  {
    await _context.ImmutableAdjustments.AddAsync(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(int id)
  {
    var adjustment = await _context.ImmutableAdjustments.FindAsync(id);
    if (adjustment != null)
    {
      _context.Remove(adjustment);
      await _context.SaveChangesAsync();      
    }
  }

  public async Task<bool> ExistsAsync(int id)
  {
    return await _context.ImmutableAdjustments.AnyAsync(a => a.Id == id);
  }

  public async Task<IEnumerable<ImmutableAdjustment>> GetAllAsNoTrackingAsync()
  {
    return await Task.FromResult(_context.ImmutableAdjustments.AsNoTracking());
  }

  public async Task<IEnumerable<ImmutableAdjustment>> GetAllAsync()
  {
    return await Task.FromResult(_context.ImmutableAdjustments);
  }

  public async Task<ImmutableAdjustment?> GetByIdAsync(int id)
  {
    return await _context.ImmutableAdjustments.FindAsync(id);
  }

  public async Task<int> GetCountAsync()
  {
    return await _context.ImmutableAdjustments.CountAsync();
  }

  public async Task UpdateAsync(ImmutableAdjustment entity)
  {
    var adjustment = await _context.ImmutableAdjustments.FindAsync(entity.Id);
    if (adjustment != null)
    {
      adjustment.Name = entity.Name;
      adjustment.Amount = entity.Amount;
      adjustment.AdjustmentType = entity.AdjustmentType;
      await _context.SaveChangesAsync();
    }
  }
}
