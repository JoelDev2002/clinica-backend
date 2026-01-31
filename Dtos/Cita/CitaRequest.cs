using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Dtos.Cita
{
    public class CitaRequest
    {
        [Required]
        public string TipoCita { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public long PacienteId { get; set; }

        [Required]
        public long MedicoId { get; set; }
    }
}
