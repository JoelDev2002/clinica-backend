using ClinicaAPI.Dtos.Paciente;

namespace ClinicaAPI.Services
{
    public interface IPacienteService
    {
        PacienteResponse createPaciente(PacienteRequest pacietneRequest);
        PacienteResponse updatePaciente(long id, PacienteRequest pacienteRequest);
        PacienteResponse getPacienteById(long id);
        List<PacienteResponse> getPacientes();
        void deletePaciente(long id);
    }
}
