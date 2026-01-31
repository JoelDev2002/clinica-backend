using ClinicaAPI.Models;

namespace ClinicaAPI.Data
{
    public interface ICitaBd
    {
        List<Cita> GetCitas();
        Cita GetCitaById(long id);
        Cita CreateCita(Cita cita);
        Cita UpdateCita(long id, Cita cita);
        void DeleteCita(long id);
    }
}
