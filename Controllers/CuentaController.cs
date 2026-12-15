using Microsoft.AspNetCore.Mvc;

namespace DidiViaja.Controllers
{
    public class CuentaController : Controller
    {
        // Muestra la pantalla de inicio de sesión
        public IActionResult Login()
        {
            return View();
        }

        // Simula el inicio de sesión y redirige al inicio
        [HttpPost]
        public IActionResult Login(string correo, string contrasena)
        {
            return RedirectToAction("Index", "Home");
        }

        // Simula cerrar sesión (coincide con el enlace del _Layout)
        public IActionResult CerrarSesion()
        {
            TempData["Mensaje"] = "Has cerrado sesión correctamente.";
            return RedirectToAction("Login");
        }
    }
}
