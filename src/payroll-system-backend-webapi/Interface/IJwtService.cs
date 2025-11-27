using System;

namespace payroll_system_backend_webapi.Interface;

public interface IJwtService
{
  public string GenerateToken(string username);
}
