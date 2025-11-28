using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Records;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Repositories;

public class RecordRepository : IRecordRepository
{
  private readonly ApplicationDbContext _context;
  public RecordRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task AddAsync(Record entity)
  {
    await _context.Records.AddAsync(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(int id)
  {
    var record = await _context.Records.FindAsync(id);
    if (record != null)
    {
      _context.Records.Remove(record);
      await _context.SaveChangesAsync();
    }
  }

  public async Task<IEnumerable<Record>> GetAllAsNoQueryAsync()
  {
    return await Task.FromResult(_context.Records.AsNoTracking());
  }

  public async Task<IEnumerable<Record>> GetAllAsync()
  {
    return await Task.FromResult(_context.Records);
  }

  public async Task<Record?> GetByIdAsync(int id)
  {
    var record = await _context.Records
      .Include(r => r.Adjustments)
      .Include(r => r.RecordBatch)
      .AsSplitQuery()
      .FirstOrDefaultAsync(r => r.Id == id);
    
    return record;
  }

  public Task UpdateAsync(Record entity)
  {
    _context.Records.Update(entity);
    return _context.SaveChangesAsync();
  }
}
