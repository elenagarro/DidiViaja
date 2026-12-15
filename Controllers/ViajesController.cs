
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DidiViaja.Models;

namespace DidiViaja.Controllers
{
    public class ViajesController : Controller
    {
        private static readonly List<Viaje> viajes = new List<Viaje>
        {
            new Viaje
            {
                ViajeId = 1,
                ClienteId = 1,
                NombreViaje = "Vacaciones familiares",
                Destino = "Cancún, México",
                FechaInicio = new DateTime(2027, 2, 10),
                FechaFin = new DateTime(2027, 2, 17),
                Estado = "Planificado",
                Activo = true
            },
            new Viaje
            {
                ViajeId = 2,
                ClienteId = 2,
                NombreViaje = "Viaje de descanso",
                Destino = "Puntarenas, Costa Rica",
                FechaInicio = new DateTime(2027, 1, 15),
                FechaFin = new DateTime(2027, 1, 20),
                Estado = "En curso",
                Activo = true
            },
            new Viaje
            {
                ViajeId = 3,
                ClienteId = 3,
                NombreViaje = "Viaje anterior",
                Destino = "Panamá",
                FechaInicio = new DateTime(2026, 6, 5),
                FechaFin = new DateTime(2026, 6, 12),
                Estado = "Finalizado",
                Activo = true
            }
        };
        [NonAction]
        public static List<Viaje> ObtenerViajes()
        {
            return viajes.ToList();
        }

        private static readonly string[] estados =
        {
            "Planificado",
            "En curso",
            "Finalizado",
            "Cancelado"
        };

        private void CargarClientes(int? clienteId = null)
        {
            var clientes = ClientesController.ObtenerClientes()
                .Where(c => c.Activo)
                .ToList();

            ViewBag.Clientes = new SelectList(
                clientes.Select(c => new
                {
                    c.ClienteId,
                    NombreCompleto = c.Nombre + " " + c.Apellidos
                }),
                "ClienteId",
                "NombreCompleto",
                clienteId
            );
        }

        private void CargarEstados(string? estado = null)
        {
            ViewBag.Estados = new SelectList(estados, estado);
        }

        public IActionResult Index(int? clienteId)
        {
            var resultado = viajes
                .Where(v => v.Activo &&
                    (!clienteId.HasValue || v.ClienteId == clienteId.Value))
                .ToList();

            ViewBag.ClientesFiltro = new SelectList(
                ClientesController.ObtenerClientes(),
                "ClienteId",
                "Nombre",
                clienteId
            );

            ViewBag.ClienteId = clienteId;

            return View(resultado);
        }

        public IActionResult Details(int id)
        {
            var viaje = viajes.FirstOrDefault(v => v.ViajeId == id);

            if (viaje == null)
            {
                return NotFound();
            }

            return View(viaje);
        }

        [HttpGet]
        public IActionResult Create()
        {
            CargarClientes();
            return View(new Viaje());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Viaje viaje)
        {
            CargarClientes(viaje.ClienteId);

            if (viaje.FechaFin < viaje.FechaInicio)
            {
                ModelState.AddModelError(
                    "FechaFin",
                    "La fecha de finalización no puede ser anterior a la fecha de inicio."
                );
            }

            var cliente = ClientesController.ObtenerClientes()
                .FirstOrDefault(c => c.ClienteId == viaje.ClienteId && c.Activo);

            if (cliente == null)
            {
                ModelState.AddModelError(
                    "ClienteId",
                    "Debe seleccionar un cliente activo."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(viaje);
            }

            viaje.ViajeId = viajes.Count > 0
                ? viajes.Max(v => v.ViajeId) + 1
                : 1;

            viaje.Estado = "Planificado";
            viaje.Activo = true;

            viajes.Add(viaje);

            TempData["Mensaje"] = "Viaje registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viaje = viajes.FirstOrDefault(v => v.ViajeId == id);

            if (viaje == null)
            {
                return NotFound();
            }

            CargarClientes(viaje.ClienteId);
            CargarEstados(viaje.Estado);

            return View(viaje);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Viaje viaje)
        {
            var viajeActual = viajes.FirstOrDefault(
                v => v.ViajeId == viaje.ViajeId);

            if (viajeActual == null)
            {
                return NotFound();
            }

            viaje.Activo = viajeActual.Activo;

            CargarClientes(viaje.ClienteId);
            CargarEstados(viaje.Estado);

            if (viaje.FechaFin < viaje.FechaInicio)
            {
                ModelState.AddModelError(
                    "FechaFin",
                    "La fecha de finalización no puede ser anterior a la fecha de inicio."
                );
            }

            if (!estados.Contains(viaje.Estado))
            {
                ModelState.AddModelError(
                    "Estado",
                    "Debe seleccionar un estado válido."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(viaje);
            }

            viajeActual.ClienteId = viaje.ClienteId;
            viajeActual.NombreViaje = viaje.NombreViaje;
            viajeActual.Destino = viaje.Destino;
            viajeActual.FechaInicio = viaje.FechaInicio;
            viajeActual.FechaFin = viaje.FechaFin;
            viajeActual.Estado = viaje.Estado;

            TempData["Mensaje"] = "Viaje actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CambiarEstado(int id)
        {
            var viaje = viajes.FirstOrDefault(v => v.ViajeId == id);

            if (viaje == null)
            {
                return NotFound();
            }

            CargarEstados(viaje.Estado);

            return View(viaje);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            var viaje = viajes.FirstOrDefault(v => v.ViajeId == id);

            if (viaje == null)
            {
                return NotFound();
            }

            if (!estados.Contains(estado))
            {
                ModelState.AddModelError(
                    "Estado",
                    "Debe seleccionar un estado válido."
                );

                CargarEstados(viaje.Estado);
                return View(viaje);
            }

            viaje.Estado = estado;

            TempData["Mensaje"] = "Estado del viaje actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult DarDeBaja(int id)
        {
            var viaje = viajes.FirstOrDefault(v => v.ViajeId == id);

            if (viaje == null)
            {
                return NotFound();
            }

            return View(viaje);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DarDeBajaConfirmar(int id)
        {
            var viaje = viajes.FirstOrDefault(v => v.ViajeId == id);

            if (viaje == null)
            {
                return NotFound();
            }

            viaje.Activo = false;

            TempData["Mensaje"] =
                "Viaje dado de baja correctamente. Su información histórica se conserva.";

            return RedirectToAction(nameof(Index));
        }
    }
}
