namespace ClinicaAPI.Dtos.Paciente
{
    public class PacienteResponse
    {
        public long PacienteId { get; set; }
        public string Nombre { get; set; }
        public long Edad { get; set; }
        public string Contacto { get; set; }
    }
}
