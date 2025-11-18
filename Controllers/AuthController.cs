using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFlutterAPI.JwtTokan;

namespace MyFlutterAPI.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly JwtToken _jwt;
        public AuthController(IConfiguration config)
        {
            _config = config;
            _jwt = new JwtToken();
        }

        [Authorize]
        [HttpPost("login")]
        public IActionResult Login(string email, string password)
        {
            // Just example validation
            if (email == "test@gmail.com" && password == "1234")
            {
                var token = _jwt.GenerateJwtToken("1", email, _config);
                return Ok(new { Token = token });
            }

            return Unauthorized("Invalid credentials");
        }
    }
}
