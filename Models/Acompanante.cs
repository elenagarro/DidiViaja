
using System.ComponentModel.DataAnnotations;

namespace DidiViaja.Models
{
    public class Acompanante
    {
        public int AcompananteId { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar los apellidos.")]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente asociado")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un viaje.")]
        [Display(Name = "Viaje asociado")]
        public string? Viajes { get; set; }

        [Display(Name = "Estado")]
        public bool Activo { get; set; } = true;
    }
}
