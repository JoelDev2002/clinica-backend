using ClinicaAPI.Dtos.Cita;

namespace ClinicaAPI.Services
{
    public interface ICitaService
    {
        CitaResponse CreateCita(CitaRequest cita);
        CitaResponse GetCitaById(long id);
        List<CitaResponse> GetCitas();
        CitaResponse ReprogramarCita(long id, ReprogramarCitaRequest cita);
        CitaResponse CompletarCita(long id, CompletarCitaRequest cita);
        void DeleteCita(long id);
    }
}
