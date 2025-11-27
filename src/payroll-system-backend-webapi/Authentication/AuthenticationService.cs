using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace payroll_system_backend_webapi.Authentication;

public class AuthenticationService : IAuthenticationService
{
  private readonly IConfiguration _configuration;
  private readonly IHttpContextAccessor _httpContextAccessor;
  public AuthenticationService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
  {
    _configuration = configuration;
    _httpContextAccessor = httpContextAccessor;
  }

  public bool IsUserAuthenticated()
  {
    var user = _httpContextAccessor.HttpContext?.User;
    return user != null && user.Identity != null && user.Identity.IsAuthenticated;
  }


  public async Task<bool> Login(string username, string password)
  {
    var validUsername = _configuration["auth:username"];
    var validPassword = _configuration["auth:password"];

    if (username == validUsername && password == validPassword)
    {
      var claims = new List<Claim>
      {
        new Claim(ClaimTypes.Name, username)
      };

      var claimsIdentity = new ClaimsIdentity(claims, "Login");

      await _httpContextAccessor.HttpContext?.SignInAsync(new ClaimsPrincipal(claimsIdentity))!;

      return true;
    }

    return false;
  }


  public async Task Logout()
  {
    await _httpContextAccessor.HttpContext?.SignOutAsync()!;
  }
}
