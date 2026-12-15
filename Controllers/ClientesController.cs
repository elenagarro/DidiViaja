
using Microsoft.AspNetCore.Mvc;
using DidiViaja.Models;

namespace DidiViaja.Controllers
{
    public class ClientesController : Controller
    {
        // Datos de prueba para la capa de presentación.
        private static readonly List<Cliente> clientes = new List<Cliente>
        {
            new Cliente
            {
                ClienteId = 1,
                Nombre = "Mariana",
                Apellidos = "Vargas Mora",
                Correo = "mariana@example.com",
                Telefono = "0000-0001",
                Activo = true
            },
            new Cliente
            {
                ClienteId = 2,
                Nombre = "Daniel",
                Apellidos = "Rojas Solano",
                Correo = "daniel@example.com",
                Telefono = "0000-0002",
                Activo = true
            },
            new Cliente
            {
                ClienteId = 3,
                Nombre = "Andrea",
                Apellidos = "Castro Jiménez",
                Correo = "andrea@example.com",
                Telefono = "0000-0003",
                Activo = false
            }
        };

        public IActionResult Index()
        {
            return View(clientes);
        }

        [NonAction]
        public static List<Cliente> ObtenerClientes()
        {
            return clientes.ToList();
        }

        public IActionResult Details(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.ClienteId == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Cliente());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            cliente.ClienteId = clientes.Count > 0
                ? clientes.Max(c => c.ClienteId) + 1
                : 1;

            cliente.Activo = true;

            clientes.Add(cliente);

            TempData["Mensaje"] = "Cliente registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.ClienteId == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Cliente cliente)
        {
            var clienteActual = clientes.FirstOrDefault(
                c => c.ClienteId == cliente.ClienteId);

            if (clienteActual == null)
            {
                return NotFound();
            }

            cliente.Activo = clienteActual.Activo;

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            clienteActual.Nombre = cliente.Nombre;
            clienteActual.Apellidos = cliente.Apellidos;
            clienteActual.Correo = cliente.Correo;
            clienteActual.Telefono = cliente.Telefono;

            TempData["Mensaje"] = "Cliente actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CambiarEstado(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.ClienteId == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        [HttpPost]
        [ActionName("CambiarEstado")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmarCambioEstado(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.ClienteId == id);

            if (cliente == null)
            {
                return NotFound();
            }

            cliente.Activo = !cliente.Activo;

            TempData["Mensaje"] = cliente.Activo
                ? "Cliente activado correctamente."
                : "Cliente desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
