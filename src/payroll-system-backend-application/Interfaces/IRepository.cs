using System;

namespace payroll_system_backend_application.Interfaces;

public interface IRepository<T>
{
  Task<T?> GetByIdAsync(int id);
  Task<IEnumerable<T>> GetAllAsync();
  Task<IEnumerable<T>> GetAllAsNoTrackingAsync();
  Task AddAsync(T entity);
  Task UpdateAsync(T entity);
  Task DeleteAsync(int id);
  Task<int> GetCountAsync();
  Task<bool> ExistsAsync(int id);
}
