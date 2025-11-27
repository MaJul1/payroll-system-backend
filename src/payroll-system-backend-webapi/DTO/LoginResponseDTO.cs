using System;

namespace payroll_system_backend_webapi.Authentication.DTO;

public class LoginResponseDTO
{
  public string Token { get; set; } = null!;
}
