using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Core.Models;
using UniversitySystem.Core.Service;

namespace UniversitySystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public IActionResult Authentication([FromBody] Login login)
        {
            var token = _loginService.Authentication(login);

            if (token == null)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            return Ok(new { token });
        }
    }
}