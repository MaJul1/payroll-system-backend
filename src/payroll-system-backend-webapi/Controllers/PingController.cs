using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace payroll_system_backend_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PingController : ControllerBase
    {
        [HttpGet]
        public IActionResult Ping(IConfiguration configuration)
        {
            string result = configuration["MaJul"] ?? "Key not found";

            return Ok(result);
        }
    }
}
