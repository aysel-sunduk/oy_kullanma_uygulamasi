using Microsoft.AspNetCore.Mvc;

namespace oy_kullan.Controllers
{
    public class HakkimizdaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
