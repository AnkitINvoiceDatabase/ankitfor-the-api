using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using MyFlutterAPI.email;
using MyFlutterAPI.IServiceuser;
using MyFlutterAPI.JwtTokan;
using MyFlutterAPI.Serviceuser;

namespace MyFlutterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAdminService _iadminService;
        private readonly IConfiguration _config;
        private readonly JwtToken _jwt;
        private readonly Emaildetails _emaildetails;

        public AdminController(IUserService userService, IConfiguration config, JwtToken jwt, IAdminService adminService ,  Emaildetails emaildetails)
        {
            _emaildetails = emaildetails;
            _userService = userService;
            _iadminService = adminService;
            _config = config;
            _jwt = jwt;
        }

        //public IActionResult Index()
        //{
        //    return View();
        //}

        //[HttpPost("login")]
        //public IActionResult Login([FromBody] LoginRequest login)
        //{
        //    var admin = _iadminService.Login(login.Email, login.Password);

        //    if (admin == null)
        //    {
        //        return Unauthorized(new
        //        {
        //            success = false,
        //            message = "Invalid email or password"
        //        });
        //    }

        //    // Token generate using your function
        //    string token = _jwt.GenerateJwtToken(admin.Id.ToString(), admin.Email, _config);

        //    return Ok(new
        //    {
        //        success = true,
        //        message = "Login successful",
        //        token = token,
        //        admin = new
        //        {
        //            admin.Id,
        //            admin.FullName,
        //            admin.Email
        //        }
        //    });
        //}


        [Authorize]
        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            string email = User.FindFirst("Email")?.Value;
            string userId = User.FindFirst("UserId")?.Value;

            return Ok(new
            {
                message = "Token verified",
                email = email,
                userId = userId
            });
        }
        [HttpPost("UploadProductImage")]
        public async Task<IActionResult> UploadProductImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            string folderPath = Path.Combine("wwwroot", "productImages");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string imageUrl = $"/productImages/{fileName}";

            return Ok(new { ImageUrl = imageUrl });
        }

    }
}
