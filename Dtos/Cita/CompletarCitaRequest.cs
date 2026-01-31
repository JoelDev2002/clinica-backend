using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Dtos.Cita
{
    public class CompletarCitaRequest
    {
        [Required(ErrorMessage = "El campo es obligatorio")]
        public string Observaciones { get; set; }

        [Required(ErrorMessage = "El campo es obligatorio")]
        public string Receta { get; set; }
    }
}
