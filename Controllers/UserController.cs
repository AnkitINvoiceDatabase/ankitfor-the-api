using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFlutterAPI.IServiceuser;
using MyFlutterAPI.JwtTokan;
using MyFlutterAPI.Model;
using MyFlutterAPI.Password;
using MyFlutterAPI.Serviceuser;

namespace MyFlutterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;
        private readonly JwtToken _jwt;
        public UserController(IUserService userService, IConfiguration config, JwtToken jwt)
        {
            _userService = userService;

            _config = config;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Registration model)
        {
            var userId = await _userService.RegisterUserAsync(model);

            var token = _jwt.GenerateJwtToken(userId.ToString(), model.Email, _config);

            return Ok(new
            {
                Message = "Registration successful",
                Token = token
            });
        }




        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetUserProfile()
        {
            return Ok(new
            {
                Id = 1,
                Name = "Ankit",
                Email = "ankit@gmail.com"
            });
        }
    }
}
