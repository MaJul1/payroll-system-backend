using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using payroll_system_backend_webapi.Authentication.DTO;
using payroll_system_backend_webapi.Interface;

namespace payroll_system_backend_webapi.Authentication;

public class AuthenticationService : IAuthenticationService
{
  private readonly IConfiguration _configuration;
  private readonly IHttpContextAccessor _httpContextAccessor;
  private readonly IJwtService _jwtService;
  public AuthenticationService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IJwtService jwtService)
  {
    _configuration = configuration;
    _httpContextAccessor = httpContextAccessor;
    _jwtService = jwtService;
  }


  public async Task<LoginResponseDTO> Login(string username, string password)
  {
    var validUsername = _configuration["auth:username"];
    var validPassword = _configuration["auth:password"];

    if (username == validUsername && password == validPassword)
    {
      var token = _jwtService.GenerateToken(username);
      return new LoginResponseDTO { Token = token };
    }

    return null!;
  }


  public async Task Logout()
  {
    await _httpContextAccessor.HttpContext?.SignOutAsync()!;
  }
}
