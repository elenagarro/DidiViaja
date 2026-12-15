using Microsoft.AspNetCore.Mvc;

namespace DidiViaja.Controllers
{
    public class ActividadesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SimularAccion(string mensaje)
        {
            TempData["Mensaje"] = mensaje;
            return RedirectToAction("Index");
        }
    }
}
