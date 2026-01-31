using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Dtos.Paciente
{
    public class PacienteRequest
    {
        [Required(ErrorMessage ="El campo nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo edad es obligatorio")]
        [Range(0, 120)]
        public long Edad { get; set; }

        [Required(ErrorMessage = "El campo contacto es obligatorio")]
        [Phone(ErrorMessage = "el numero de telefono no es valido")]
        public string Contacto { get; set; }
    }
}
