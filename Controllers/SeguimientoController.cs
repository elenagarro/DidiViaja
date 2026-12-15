
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using DidiViaja.Models;

namespace DidiViaja.Controllers
{
    public class SeguimientoController : Controller
    {
        public IActionResult Index(int? viajeId)
        {
            // Obtener todos los viajes activos.
            var viajes = ViajesController.ObtenerViajes()
                .Where(v => v.Activo)
                .ToList();

            // RESUMEN GENERAL DE VIAJES.
            ViewBag.TotalViajes = viajes.Count;

            ViewBag.ViajesPlanificados = viajes.Count(
                v => v.Estado == "Planificado");

            ViewBag.ViajesEnCurso = viajes.Count(
                v => v.Estado == "En curso");

            ViewBag.ViajesFinalizados = viajes.Count(
                v => v.Estado == "Finalizado");

            // Obtener todas las reservas activas.
            var todasLasReservas = ReservasController.ObtenerReservas()
                .Where(r => r.Activo)
                .ToList();

            // RESUMEN GENERAL DE RESERVAS.
            ViewBag.TotalReservasGenerales = todasLasReservas.Count;

            ViewBag.ReservasPendientesGenerales = todasLasReservas.Count(
                r => r.Estado == "Pendiente");

            ViewBag.ReservasConfirmadasGenerales = todasLasReservas.Count(
                r => r.Estado == "Confirmada");

            ViewBag.ReservasCompletadasGenerales = todasLasReservas.Count(
                r => r.Estado == "Completada");

            ViewBag.ReservasCanceladasGenerales = todasLasReservas.Count(
                r => r.Estado == "Cancelada");

            // Enviar los viajes a la vista.
            ViewBag.Viajes = viajes;
            ViewBag.ViajeSeleccionadoId = viajeId;

            // Si no se selecciona un viaje, mostrar el resumen general.
            if (!viajeId.HasValue)
            {
                return View();
            }

            // Buscar el viaje seleccionado.
            var viaje = viajes.FirstOrDefault(
                v => v.ViajeId == viajeId.Value);

            if (viaje == null)
            {
                return NotFound();
            }

            // Obtener los datos del cliente.
            var cliente = ClientesController.ObtenerClientes()
                .FirstOrDefault(c => c.ClienteId == viaje.ClienteId);

            // Obtener los acompañantes activos del cliente.
            var acompanantes = AcompanantesController.ObtenerAcompanantes()
                .Where(a => a.ClienteId == viaje.ClienteId && a.Activo)
                .ToList();

            // Obtener las reservas activas del viaje seleccionado.
            var reservas = todasLasReservas
                .Where(r => r.ViajeId == viaje.ViajeId)
                .ToList();

            // Enviar información del viaje seleccionado a la vista.
            ViewBag.ViajeSeleccionado = viaje;
            ViewBag.Cliente = cliente;
            ViewBag.Acompanantes = acompanantes;
            ViewBag.Reservas = reservas;

            // RESUMEN DE RESERVAS DEL VIAJE SELECCIONADO.
            ViewBag.TotalReservas = reservas.Count;

            ViewBag.ReservasPendientes = reservas.Count(
                r => r.Estado == "Pendiente");

            ViewBag.ReservasConfirmadas = reservas.Count(
                r => r.Estado == "Confirmada");

            ViewBag.ReservasCompletadas = reservas.Count(
                r => r.Estado == "Completada");

            ViewBag.ReservasCanceladas = reservas.Count(
                r => r.Estado == "Cancelada");

            return View();
        }
    }
}
