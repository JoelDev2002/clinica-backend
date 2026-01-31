namespace ClinicaAPI.Dtos.Medico
{
    public class MedicoResponse
    {
        public long MedicoId { get; set; }
        public string Nombre { get; set; }
        public long Edad { get; set; }
        public string Contacto { get; set; }
        public string Especialidad { get; set; }
    }
}
