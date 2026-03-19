#if DEBUG
using Microsoft.AspNetCore.Mvc;
using DomainLayer.InterfaceJWT; // đổi namespace theo IPasswordHasher của bạn

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("dev")]
    public class DevToolsController : ControllerBase
    {
        private readonly IPasswordHasher _passwordHasher;

        public DevToolsController(IPasswordHasher passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        [HttpGet("hash")]
        public IActionResult Hash([FromQuery] string pwd)
        {
            var hash = _passwordHasher.HashPassword(pwd);
            return Ok(new { pwd, hash });
        }
    }
}
#endif
