using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_webapi.Authentication;
using payroll_system_backend_webapi.Authentication.DTO;

namespace payroll_system_backend_webapi.Controllers.Private
{
    [Route("api/auth")]
    [ApiController]
    [EndpointGroupName("private")]
    [Authorize]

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
            var response = await _authenticationService.Login(request.Username, request.Password);
            if (response == null)
            {
                return Unauthorized(new { Message = "Invalid username or password" });
            }
            return Ok(response);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authenticationService.Logout();
            return Ok(new { Message = "Logout successful" });
        }

        [HttpGet("status")]
        [Authorize]
        public IActionResult IsAuthenticated()
        {
            return Ok();
        }
    }
}
