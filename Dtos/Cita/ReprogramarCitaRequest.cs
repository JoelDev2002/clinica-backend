using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Dtos.Cita
{
    public class ReprogramarCitaRequest
    {
        [Required(ErrorMessage ="El campo es obligatorio")]
        public DateTime NuevaFecha { get; set; }
    }
}
