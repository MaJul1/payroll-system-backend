using Microsoft.EntityFrameworkCore;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_infrastructure.Persistance;

public class LedgerRepository : IRepository<Ledger>
{
  private readonly ApplicationDbContext _context;
  public LedgerRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task AddAsync(Ledger entity)
  {
    await _context.Ledgers.AddAsync(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(int id)
  {
    var ledger = await _context.Ledgers.FindAsync(id);
    if (ledger != null)
    {
      _context.Remove(ledger);
      await _context.SaveChangesAsync();      
    }
  }

  public async Task<bool> ExistsAsync(int id)
  {
    return await _context.Ledgers.AnyAsync(l => l.Id == id);
  }

  public async Task<IEnumerable<Ledger>> GetAllAsNoTrackingAsync()
  {
    return await Task.FromResult(_context.Ledgers.Include(l => l.ImmutableAdjustments).AsNoTracking());
  }

  public async Task<IEnumerable<Ledger>> GetAllAsync()
  {
    return await Task.FromResult(_context.Ledgers.Include(l => l.ImmutableAdjustments));
  }

  public async Task<Ledger?> GetByIdAsync(int id)
  {
    return await _context.Ledgers.Include(l => l.ImmutableAdjustments).FirstOrDefaultAsync(l => l.Id == id);
  }

  public Task<int> GetCountAsync()
  {
    return _context.Ledgers.CountAsync();
  }

  public async Task UpdateAsync(Ledger entity)
  {
    var ledger = await _context.Ledgers.FindAsync(entity.Id);
    if (ledger != null)
    {
      ledger.EmployeeId = entity.EmployeeId;
      ledger.EndDate = entity.EndDate;
      ledger.FullName = entity.FullName;
      ledger.GrossPay = entity.GrossPay;
      ledger.StartDate = entity.StartDate;
      ledger.NetPay = entity.NetPay;
      ledger.IsArchived = entity.IsArchived;

      await _context.SaveChangesAsync();
    }
  }
}