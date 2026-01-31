using ClinicaAPI.Dtos.Paciente;
using ClinicaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {
        private readonly IPacienteService _pacienteService;
        public PacienteController(IPacienteService pacienteService)
        {
            _pacienteService = pacienteService;
        }

        [HttpGet]
        public ActionResult<List<PacienteResponse>>GetAllPacientes()
        {
            List<PacienteResponse> pacientes = _pacienteService.getPacientes();

            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public ActionResult<PacienteResponse> GetPacienteById(long id)
        {
            PacienteResponse paciente = _pacienteService.getPacienteById(id);
            return Ok(paciente);
        }

        [HttpPost]
        public ActionResult<PacienteResponse> CreatePaciente([FromBody] PacienteRequest paciente)
        {
            PacienteResponse pacienteCreado = _pacienteService.createPaciente(paciente);
            return Created("", pacienteCreado);
        }

        [HttpDelete("{id}")]
        public ActionResult DeletePaciente(long id)
        {
            _pacienteService.deletePaciente(id);
            return NoContent();
        }
    }
}
