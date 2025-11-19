using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using MyFlutterAPI.email;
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
        private readonly Emaildetails _emaildetails;

        public UserController(IUserService userService, IConfiguration config, JwtToken jwt ,Emaildetails emaildetails)
        {
            _emaildetails = emaildetails;
            _userService = userService;
            _config = config;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Registration model)
        {

            try
            {
                Random random = new Random();
                string otp = random.Next(100000, 999999).ToString();
                if (!_emaildetails.IsValidEmail(model.Email))
                    return BadRequest("Invalid Email Format");
                var sendResult = await _emaildetails.SendOtpToEmail(model.Email, otp);
                if (!sendResult)
                    return BadRequest("OTP sending failed. Try again.");
                var userId = await _userService.RegisterUserAsync(model);
                var token = _jwt.GenerateJwtToken(userId.ToString(), model.Email, _config);
                return Ok(new
                {
                    Message = "Registration successful",
                    Token = token
                });
            }
            catch (Exception ex)
            {
                throw;
            }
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


        [Authorize]  // JWT required
        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart(AddToCartModel model)
        {
            var (msg, status) = await _userService.AddToCartAsync(model);

            return Ok(new
            {
                success = status == 1,
                message = msg
            });
        }


        [Authorize]
        [HttpGet("GetProducts")]
        public IActionResult GetProducts( int userid  )
        {
            return null;
        }


    }
}
