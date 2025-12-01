using System;
using payroll_system_backend_webapi.Authentication.DTO;

namespace payroll_system_backend_webapi.Authentication;

public interface IAuthenticationService
{
  public Task<LoginResponseDTO> Login(string username, string password);
  public Task Logout();
}
