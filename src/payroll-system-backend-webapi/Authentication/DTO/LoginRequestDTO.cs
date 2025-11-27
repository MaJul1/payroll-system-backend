using System;

namespace payroll_system_backend_webapi.Authentication.DTO;

public class LoginRequestDTO
{
  public string Username { get; set; } = null!;
  public string Password { get; set; } = null!;
}
