using System;

namespace payroll_system_backend_webapi.Authentication;

public interface IAuthenticationService
{
  public Task<bool> Login(string username, string password);
  public Task Logout();
  public bool IsUserAuthenticated();
}
