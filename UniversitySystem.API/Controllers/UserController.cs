using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using UniversitySystem.Core.DTO;
using UniversitySystem.Core.Service;

namespace UniversitySystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userServic;
        private readonly IConfiguration configuration;

        public UserController(IUserService _userServic, IConfiguration _configuration)
        {
            userServic = _userServic;
            configuration = _configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.UsernameOrEmail) || string.IsNullOrWhiteSpace(model.Password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            try
            {
                // 1. التحقق من المستخدم وكلمة المرور والصلاحية
                var user = userServic.AuthenticateAdmin(model.UsernameOrEmail, model.Password);

                // 2. إنشاء التوكن
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Userid.ToString()!),
                    new Claim(ClaimTypes.Name, user.Username!),
                    new Claim(ClaimTypes.Role, user.Rolename!)
                };

                var jwt = new JwtSecurityToken(
                    issuer: "UniversitySystemAPI",
                    audience: "UniversitySystemUsers",
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(24),
                    signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

                // 3. الرد بالشكل الذي ينتظره Angular، بدون Passwordhash
                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(jwt),
                    user = new
                    {
                        userid = user.Userid,
                        fullname = user.Fullname,
                        username = user.Username,
                        email = user.Email,
                        roleid = user.Roleid,
                        rolename = user.Rolename
                    }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception)
            {
                // لا نرسل تفاصيل الخطأ الداخلي للمتصفح
                return StatusCode(500, new { message = "An internal server error occurred." });
            }
        }
    }
}