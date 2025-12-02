using Microsoft.AspNetCore.Mvc;

namespace OMSUI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (TempData["val"] != null)
            {
                string msg = TempData["val"].ToString();
            }
            return View();
        }
    }
}
