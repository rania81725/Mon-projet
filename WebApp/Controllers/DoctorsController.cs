using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class DoctorsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
