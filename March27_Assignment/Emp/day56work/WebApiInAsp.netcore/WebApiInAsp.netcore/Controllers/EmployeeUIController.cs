using Microsoft.AspNetCore.Mvc;

namespace WebApiInAsp.netcore.Controllers
{
    public class EmployeeUIController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
