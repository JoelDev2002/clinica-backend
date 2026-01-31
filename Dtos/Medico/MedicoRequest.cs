using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Dtos.Medico
{
    public class MedicoRequest
    {
        [Required(ErrorMessage ="El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria")]
        [Range(0, 120)]
        public long Edad { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio")]
        [Phone (ErrorMessage ="el numero de telefono no es valido")]
        public string Contacto { get; set; }

        [Required(ErrorMessage = "La especialidad es obligatoria")]
        [StringLength(50,MinimumLength =3, ErrorMessage ="el campo especialidad tiene un limite de caracteres entre el 3 hasta 50 caracteres")]
        public string Especialidad { get; set; }
    }
}
