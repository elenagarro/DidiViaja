
using System.ComponentModel.DataAnnotations;

namespace DidiViaja.Models
{
    public class Reserva
    {
        public int ReservaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un viaje.")]
        [Display(Name = "Viaje asociado")]
        public int ViajeId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de servicio.")]
        [Display(Name = "Tipo de servicio")]
        public string TipoServicio { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar el proveedor.")]
        [Display(Name = "Proveedor")]
        public string Proveedor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la fecha del servicio.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha del servicio")]
        public DateTime FechaServicio { get; set; }

        [Display(Name = "Hora de inicio")]
        [DataType(DataType.Time)]
        public TimeSpan? HoraInicio { get; set; }

        [Display(Name = "Hora de finalización")]
        [DataType(DataType.Time)]
        public TimeSpan? HoraFin { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el estado.")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente";

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;
    }
}
