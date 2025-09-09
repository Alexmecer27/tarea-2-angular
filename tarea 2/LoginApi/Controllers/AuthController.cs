using Microsoft.AspNetCore.Mvc;
using LoginApi.Models;
using Microsoft.AspNetCore.Http;

namespace LoginApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static readonly List<User> Users = new List<User>
        {
            new User { Username = "admin", Password = "1234" },
            new User { Username = "user", Password = "abcd" }
        };

        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            var validUser = Users.FirstOrDefault(u => u.Username == user.Username && u.Password == user.Password);
            if (validUser == null)
                return Unauthorized(new { message = "Credenciales inválidas" });

            Response.Cookies.Append("username", validUser.Username, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            });

            return Ok(new { message = "Login exitoso" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("username");
            return Ok(new { message = "Logout exitoso" });
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            if (Request.Cookies.TryGetValue("username", out var username))
                return Ok(new { username });
            return Unauthorized(new { message = "No autenticado" });
        }
    }
}