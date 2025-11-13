using Microsoft.AspNetCore.Mvc;

namespace Attribute_Based_Convention.Controllers
{
    public class Admin : Controller
    {
        [Route("Admin/Index")]
        [Route("Admin")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("Admin/About")]
        public IActionResult About()
        {
            return View();
        }
    }
}
