using Microsoft.AspNetCore.Mvc;

namespace dotnetcoreapplication.Controllers
{
    public class CompanyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
