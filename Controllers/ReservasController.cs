
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DidiViaja.Models;

namespace DidiViaja.Controllers
{
    public class ReservasController : Controller
    {
        private static readonly List<Reserva> reservas = new List<Reserva>
        {
            new Reserva
            {
                ReservaId = 1,
                ViajeId = 1,
                TipoServicio = "Vuelo",
                Proveedor = "Aerolíneas Ejemplo",
                FechaServicio = new DateTime(2027, 2, 10),
                HoraInicio = new TimeSpan(8, 30, 0),
                HoraFin = new TimeSpan(12, 30, 0),
                Estado = "Confirmada",
                Activo = true
            },
            new Reserva
            {
                ReservaId = 2,
                ViajeId = 1,
                TipoServicio = "Hospedaje",
                Proveedor = "Hotel Caribe",
                FechaServicio = new DateTime(2027, 2, 10),
                HoraInicio = new TimeSpan(15, 0, 0),
                HoraFin = new TimeSpan(11, 0, 0),
                Estado = "Pendiente",
                Activo = true
            },
            new Reserva
            {
                ReservaId = 3,
                ViajeId = 2,
                TipoServicio = "Tour",
                Proveedor = "Tours del Pacífico",
                FechaServicio = new DateTime(2027, 1, 17),
                HoraInicio = new TimeSpan(9, 0, 0),
                HoraFin = new TimeSpan(13, 0, 0),
                Estado = "Completada",
                Activo = true
            }
        };
        [NonAction]
        public static List<Reserva> ObtenerReservas()
        {
            return reservas.ToList();
        }

        private static readonly string[] tiposServicio =
        {
            "Vuelo",
            "Hospedaje",
            "Tour",
            "Transporte",
            "Alquiler de vehículo"
        };

        private static readonly string[] estados =
        {
            "Pendiente",
            "Confirmada",
            "Cancelada",
            "Completada"
        };

        private void CargarViajes(int? viajeId = null)
        {
            var listaViajes = ViajesController.ObtenerViajes()
                .Where(v => v.Activo)
                .ToList();

            ViewBag.Viajes = new SelectList(
                listaViajes.Select(v => new
                {
                    v.ViajeId,
                    Nombre = v.NombreViaje + " - " + v.Destino
                }),
                "ViajeId",
                "Nombre",
                viajeId
            );
        }

        private void CargarTipos(string? tipo = null)
        {
            ViewBag.TiposServicio = new SelectList(tiposServicio, tipo);
        }

        private void CargarEstados(string? estado = null)
        {
            ViewBag.Estados = new SelectList(estados, estado);
        }

        public IActionResult Index(int? viajeId)
        {
            var resultado = reservas
                .Where(r => r.Activo &&
                    (!viajeId.HasValue || r.ViajeId == viajeId.Value))
                .ToList();

            CargarViajes(viajeId);
            ViewBag.ViajeId = viajeId;

            return View(resultado);
        }

        public IActionResult Details(int id)
        {
            var reserva = reservas.FirstOrDefault(r => r.ReservaId == id);

            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        [HttpGet]
        public IActionResult Create()
        {
            CargarViajes();
            CargarTipos();

            return View(new Reserva());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Reserva reserva)
        {
            CargarViajes(reserva.ViajeId);
            CargarTipos(reserva.TipoServicio);

            var viaje = ViajesController.ObtenerViajes()
                .FirstOrDefault(v => v.ViajeId == reserva.ViajeId && v.Activo);

            if (viaje == null)
            {
                ModelState.AddModelError(
                    "ViajeId",
                    "Debe seleccionar un viaje activo."
                );
            }

            if (!tiposServicio.Contains(reserva.TipoServicio))
            {
                ModelState.AddModelError(
                    "TipoServicio",
                    "Debe seleccionar un tipo de servicio válido."
                );
            }

            if (!estados.Contains(reserva.Estado))
            {
                reserva.Estado = "Pendiente";
            }

            if (reserva.HoraInicio.HasValue &&
                reserva.HoraFin.HasValue &&
                reserva.HoraFin <= reserva.HoraInicio)
            {
                ModelState.AddModelError(
                    "HoraFin",
                    "La hora de finalización debe ser posterior a la hora de inicio."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(reserva);
            }

            reserva.ReservaId = reservas.Count > 0
                ? reservas.Max(r => r.ReservaId) + 1
                : 1;

            reserva.Estado = "Pendiente";
            reserva.Activo = true;

            reservas.Add(reserva);

            TempData["Mensaje"] = "Reserva registrada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var reserva = reservas.FirstOrDefault(r => r.ReservaId == id);

            if (reserva == null)
            {
                return NotFound();
            }

            CargarViajes(reserva.ViajeId);
            CargarTipos(reserva.TipoServicio);
            CargarEstados(reserva.Estado);

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Reserva reserva)
        {
            var reservaActual = reservas.FirstOrDefault(
                r => r.ReservaId == reserva.ReservaId);

            if (reservaActual == null)
            {
                return NotFound();
            }

            reserva.Activo = reservaActual.Activo;

            CargarViajes(reserva.ViajeId);
            CargarTipos(reserva.TipoServicio);
            CargarEstados(reserva.Estado);

            if (!tiposServicio.Contains(reserva.TipoServicio))
            {
                ModelState.AddModelError("TipoServicio", "Seleccione un servicio válido.");
            }

            if (!estados.Contains(reserva.Estado))
            {
                ModelState.AddModelError("Estado", "Seleccione un estado válido.");
            }

            if (reserva.HoraInicio.HasValue &&
                reserva.HoraFin.HasValue &&
                reserva.HoraFin <= reserva.HoraInicio)
            {
                ModelState.AddModelError(
                    "HoraFin",
                    "La hora de finalización debe ser posterior a la hora de inicio."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(reserva);
            }

            reservaActual.ViajeId = reserva.ViajeId;
            reservaActual.TipoServicio = reserva.TipoServicio;
            reservaActual.Proveedor = reserva.Proveedor;
            reservaActual.FechaServicio = reserva.FechaServicio;
            reservaActual.HoraInicio = reserva.HoraInicio;
            reservaActual.HoraFin = reserva.HoraFin;
            reservaActual.Estado = reserva.Estado;

            TempData["Mensaje"] = "Reserva actualizada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CambiarEstado(int id)
        {
            var reserva = reservas.FirstOrDefault(r => r.ReservaId == id);

            if (reserva == null)
            {
                return NotFound();
            }

            CargarEstados(reserva.Estado);

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            var reserva = reservas.FirstOrDefault(r => r.ReservaId == id);

            if (reserva == null)
            {
                return NotFound();
            }

            if (!estados.Contains(estado))
            {
                CargarEstados(reserva.Estado);
                ModelState.AddModelError("Estado", "Seleccione un estado válido.");
                return View(reserva);
            }

            reserva.Estado = estado;

            TempData["Mensaje"] = "Estado de la reserva actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult DarDeBaja(int id)
        {
            var reserva = reservas.FirstOrDefault(r => r.ReservaId == id);

            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DarDeBajaConfirmar(int id)
        {
            var reserva = reservas.FirstOrDefault(r => r.ReservaId == id);

            if (reserva == null)
            {
                return NotFound();
            }

            reserva.Activo = false;

            TempData["Mensaje"] =
                "Reserva dada de baja correctamente. Su información histórica se conserva.";

            return RedirectToAction(nameof(Index));
        }
    }
}
