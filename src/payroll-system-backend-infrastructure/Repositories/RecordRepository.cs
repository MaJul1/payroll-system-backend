using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_application.Records;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

namespace payroll_system_backend_infrastructure.Repositories;

public class RecordRepository : IRepository<Record>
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

  public async Task<bool> ExistsAsync(int id)
  {
    return await _context.Records.AnyAsync(r => r.Id == id);
  }

  public async Task<IEnumerable<Record>> GetAllAsNoTrackingAsync()
  {
    return await Task.FromResult(_context.Records.Include(r => r.Adjustments).AsNoTracking());
  }

  public async Task<IEnumerable<Record>> GetAllAsync()
  {
    return await Task.FromResult(_context.Records.Include(r => r.Adjustments));
  }

  public async Task<Record?> GetByIdAsync(int id)
  {
    var record = await _context.Records
      .Include(r => r.Adjustments)
      .AsSplitQuery()
      .FirstOrDefaultAsync(r => r.Id == id);
    
    return record;
  }

  public Task<int> GetCountAsync()
  {
    return _context.Records.CountAsync();
  }

  public async Task UpdateAsync(Record entity)
  {
    var record = await _context.Records
    .Include(r => r.Adjustments)
    .FirstOrDefaultAsync(r => r.Id == entity.Id) 
    ?? throw new ArgumentNullException("Unable to find record");

    record.Adjustments.Clear();
    if (record != null)
    {
      record.EmployeeId = entity.EmployeeId;
      record.FullName = entity.FullName;
      record.HoursGarnered = entity.HoursGarnered;
      record.Late = entity.Late;
      record.Overtime = entity.Overtime;
      record.HourlyRate = entity.HourlyRate;
      record.Adjustments = entity.Adjustments;

      await _context.SaveChangesAsync();
    }
  }
}
