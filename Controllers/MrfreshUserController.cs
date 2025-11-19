using Microsoft.AspNetCore.Mvc;

namespace MyFlutterAPI.Controllers
{
    public class MrfreshUserController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public IActionResult Index()
        {
            return PhysicalFile(
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/htmlview/index.html"),
                "text/html"
            );
        }
    }
}
