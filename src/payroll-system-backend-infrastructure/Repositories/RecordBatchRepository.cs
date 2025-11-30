using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Repositories;

public class RecordBatchRepository : IRepository<RecordBatch>
{
  private readonly ApplicationDbContext _context;
  public RecordBatchRepository(ApplicationDbContext context)
  {
    _context = context;
  }
  public async Task AddAsync(RecordBatch entity)
  {
    await _context.RecordBatches.AddAsync(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(int id)
  {
    var entity = await _context.RecordBatches.FindAsync(id);
    if (entity != null)
    {
      _context.RecordBatches.Remove(entity);
      await _context.SaveChangesAsync();
    }
    else
    {
      throw new Exception("RecordBatch not found");
    }
  }

  public async Task<bool> ExistsAsync(int id)
  {
    return await _context.RecordBatches.AnyAsync(rb => rb.Id == id);
  }

  public async Task<IEnumerable<RecordBatch>> GetAllAsNoTrackingAsync()
  {
    return await Task.FromResult(_context.RecordBatches.Include(r=> r.Records).AsNoTracking());
  }

  public async Task<IEnumerable<RecordBatch>> GetAllAsync()
  {
    return await Task.FromResult(_context.RecordBatches.Include(r=> r.Records));
  }

  public async Task<RecordBatch?> GetByIdAsync(int id)
  {
    return await _context.RecordBatches
      .Include(rb => rb.Records)
      .ThenInclude(r => r.Adjustments)
      .AsSplitQuery()
      .FirstOrDefaultAsync(rb => rb.Id == id);
  }

  public async Task<int> GetCountAsync()
  {
    return await _context.RecordBatches.CountAsync();
  }

  public async Task UpdateAsync(RecordBatch entity)
  {
    var existingEntity = await _context.RecordBatches.FindAsync(entity.Id);
    if (existingEntity != null)
    {
      existingEntity.Name = entity.Name;
      existingEntity.EndDate = entity.EndDate;
      existingEntity.StartDate = entity.StartDate;
      await _context.SaveChangesAsync();
    }
    else
    {
      throw new Exception("RecordBatch not found");
    }
  }
}
