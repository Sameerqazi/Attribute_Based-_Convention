using Microsoft.AspNetCore.Mvc;

namespace Attribute_Based_Convention.Controllers
{
    public class HomeController : Controller
    {
        [Route("")]
        [Route("Home/Index")]
        [Route("Home")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("Home/Details")]
        public IActionResult Details()
        {
            return View();
        }
    }
}
