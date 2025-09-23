using Microsoft.AspNetCore.Mvc;

namespace StockTracking_Dapper_UI.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
