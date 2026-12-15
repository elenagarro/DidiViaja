
using System.ComponentModel.DataAnnotations;

namespace DidiViaja.Models
{
    public class Viaje
    {
        public int ViajeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del viaje.")]
        [Display(Name = "Nombre del viaje")]
        public string NombreViaje { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar el destino.")]
        [Display(Name = "Destino")]
        public string Destino { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la fecha de inicio.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de inicio")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "Debe ingresar la fecha de finalización.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de finalización")]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el estado.")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Planificado";

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;
    }
}
