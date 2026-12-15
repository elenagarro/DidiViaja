
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DidiViaja.Models;

namespace DidiViaja.Controllers
{
    public class AcompanantesController : Controller
    {
        // Datos de prueba para las interfaces.
        private static readonly List<Acompanante> acompanantes =
            new List<Acompanante>
        {
            new Acompanante
            {
                AcompananteId = 1,
                Nombre = "Sofia",
                Apellidos = "Vargas Mora",
                ClienteId = 1,
                Viajes = "Panamá - 2026",
                Activo = true
            },
            new Acompanante
            {
                AcompananteId = 2,
                Nombre = "Gabriel",
                Apellidos = "Rojas Solano",
                ClienteId = 2,
                Viajes = "México - 2026",
                Activo = true
            },
            new Acompanante
            {
                AcompananteId = 3,
                Nombre = "Lucia",
                Apellidos = "Castro Jiménez",
                ClienteId = 3,
                Viajes = "Colombia - 2025",
                Activo = false
            }
        };

        // Viajes de prueba asociados a los clientes.
        private static readonly Dictionary<int, List<string>> viajesClientes =
            new Dictionary<int, List<string>>
        {
            {
                1, new List<string>
                {
                    "Panamá - 2026",
                    "Estados Unidos - 2027"
                }
            },
            {
                2, new List<string>
                {
                    "México - 2026",
                    "España - 2027"
                }
            },
            {
                3, new List<string>
                {
                    "Colombia - 2025"
                }
            }
        };

        [NonAction]
        public static List<Acompanante> ObtenerAcompanantes()
        {
            return acompanantes.ToList();
        }


        private void CargarClientes(int clienteId = 0)
        {
            var clientes = ClientesController.ObtenerClientes()
                .Where(c => c.Activo || c.ClienteId == clienteId)
                .Select(c => new
                {
                    c.ClienteId,
                    NombreCompleto = c.Nombre + " " + c.Apellidos
                })
                .ToList();

            ViewBag.Clientes = new SelectList(
                clientes,
                "ClienteId",
                "NombreCompleto",
                clienteId);
        }

        private void CargarNombreCliente(int clienteId)
        {
            var cliente = ClientesController.ObtenerClientes()
                .FirstOrDefault(c => c.ClienteId == clienteId);

            ViewBag.NombreCliente = cliente != null
                ? cliente.Nombre + " " + cliente.Apellidos
                : "Cliente no disponible";
        }

        private void CargarViajes()
        {
            ViewBag.ViajesClientes = viajesClientes;
        }

        public IActionResult Index()
        {
            ViewBag.NombresClientes =
                ClientesController.ObtenerClientes()
                .ToDictionary(
                    c => c.ClienteId,
                    c => c.Nombre + " " + c.Apellidos);

            return View(acompanantes);
        }

        public IActionResult Details(int id)
        {
            var acompanante = acompanantes.FirstOrDefault(
                a => a.AcompananteId == id);

            if (acompanante == null)
            {
                return NotFound();
            }

            CargarNombreCliente(acompanante.ClienteId);

            return View(acompanante);
        }

        [HttpGet]
        public IActionResult Create()
        {
            CargarClientes();
            CargarViajes();

            return View(new Acompanante());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Acompanante acompanante)
        {
            var cliente = ClientesController.ObtenerClientes()
                .FirstOrDefault(c =>
                    c.ClienteId == acompanante.ClienteId && c.Activo);

            if (cliente == null)
            {
                ModelState.AddModelError(
                    "ClienteId",
                    "Debe seleccionar un cliente activo.");
            }

            if (!viajesClientes.TryGetValue(
                    acompanante.ClienteId, out var viajes) ||
                string.IsNullOrWhiteSpace(acompanante.Viajes) ||
                !viajes.Contains(acompanante.Viajes))
            {
                ModelState.AddModelError(
                    "Viajes",
                    "Debe seleccionar un viaje asociado al cliente.");
            }

            if (!ModelState.IsValid)
            {
                CargarClientes(acompanante.ClienteId);
                CargarViajes();

                return View(acompanante);
            }

            acompanante.AcompananteId = acompanantes.Count > 0
                ? acompanantes.Max(a => a.AcompananteId) + 1
                : 1;

            acompanante.Activo = true;

            acompanantes.Add(acompanante);

            TempData["Mensaje"] =
                "Acompañante registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var acompanante = acompanantes.FirstOrDefault(
                a => a.AcompananteId == id);

            if (acompanante == null)
            {
                return NotFound();
            }

            CargarClientes(acompanante.ClienteId);

            return View(acompanante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Acompanante acompanante)
        {
            var acompananteActual = acompanantes.FirstOrDefault(
                a => a.AcompananteId == acompanante.AcompananteId);

            if (acompananteActual == null)
            {
                return NotFound();
            }

            acompanante.Activo = acompananteActual.Activo;
            acompanante.Viajes = acompananteActual.Viajes;

            ModelState.Remove(nameof(Acompanante.Viajes));

            if (acompanante.ClienteId != acompananteActual.ClienteId)
            {
                ModelState.AddModelError(
                    "ClienteId",
                    "No se puede cambiar el cliente asociado al historial de viajes.");
            }

            if (!ModelState.IsValid)
            {
                CargarClientes(acompananteActual.ClienteId);

                return View(acompanante);
            }

            acompananteActual.Nombre = acompanante.Nombre;
            acompananteActual.Apellidos = acompanante.Apellidos;

            TempData["Mensaje"] =
                "Acompañante actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Desactivar(int id)
        {
            var acompanante = acompanantes.FirstOrDefault(
                a => a.AcompananteId == id);

            if (acompanante == null)
            {
                return NotFound();
            }

            if (!acompanante.Activo)
            {
                return RedirectToAction(nameof(Index));
            }

            CargarNombreCliente(acompanante.ClienteId);

            return View(acompanante);
        }

        [HttpPost]
        [ActionName("Desactivar")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmarDesactivacion(int id)
        {
            var acompanante = acompanantes.FirstOrDefault(
                a => a.AcompananteId == id);

            if (acompanante == null)
            {
                return NotFound();
            }

            acompanante.Activo = false;

            TempData["Mensaje"] =
                "Acompañante desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
