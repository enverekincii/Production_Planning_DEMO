using Microsoft.AspNetCore.Mvc;

namespace UretimPlanlama.Controllers
{
    public class PlanningController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
