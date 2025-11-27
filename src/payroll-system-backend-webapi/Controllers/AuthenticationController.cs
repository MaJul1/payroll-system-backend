using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_webapi.Authentication;
using payroll_system_backend_webapi.Authentication.DTO;

namespace payroll_system_backend_webapi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var isAuthenticated = await _authenticationService.Login(request.Username, request.Password);
            if (isAuthenticated)
            {
                return Ok(new { Message = "Login successful" });
            }
            return Unauthorized(new { Message = "Invalid credentials" });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authenticationService.Logout();
            return Ok(new { Message = "Logout successful" });
        }

        [HttpGet("status")]
        public IActionResult IsAuthenticated()
        {
            var isAuthenticated = _authenticationService.IsUserAuthenticated();
            return Ok(new { IsAuthenticated = isAuthenticated });
        }
    }
}
