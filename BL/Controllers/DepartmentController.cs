using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    public class DepartmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
