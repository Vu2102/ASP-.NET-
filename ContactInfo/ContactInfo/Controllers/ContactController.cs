using Microsoft.AspNetCore.Mvc;

namespace ContactInfo.Controllers
{
    public class ContactController : Controller
    {
        // tao Action Index
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Address()
        {
            ViewBag.Address = "Thái Nguyên";
            return View();
        }
        public IActionResult Phone()
        {
            ViewData["Phone"] = "012345";
            return View();
        }
    }
}
