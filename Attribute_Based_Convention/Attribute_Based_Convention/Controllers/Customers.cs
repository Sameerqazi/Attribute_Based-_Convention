using Microsoft.AspNetCore.Mvc;

namespace Attribute_Based_Convention.Controllers
{
    public class Customers : Controller
    {
        [Route("Customers/Index")]
        [Route("Customers")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("Customers/Info")]
        public IActionResult Info()
        {
            return View();
        }
    }
}
