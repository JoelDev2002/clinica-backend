using ClinicaAPI.Dtos.Cita;
using ClinicaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitaController : ControllerBase
    {
        private readonly ICitaService _citaService;
        public CitaController(ICitaService citaService)
        {
            _citaService = citaService;
        }

        [HttpPost]
        public ActionResult<CitaResponse> CreateCita([FromBody] CitaRequest cita)
        {
            CitaResponse citaCreada = _citaService.CreateCita(cita);
            return Created("", citaCreada);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteCita(long id)
        {
            _citaService.DeleteCita(id);
            return NoContent();
        }

        [HttpGet("{id}")]
        public ActionResult<CitaResponse> GetCitaById(long id)
        {
            CitaResponse cita = _citaService.GetCitaById(id);
            return Ok(cita);
        }

        [HttpGet]
        public ActionResult<List<CitaResponse>> GetAllCitas()
        {
            List<CitaResponse> citas = _citaService.GetCitas();
            return Ok(citas);
        }

        [HttpPut("{id}")]
        public ActionResult<CitaResponse> ReprogramarCita(long id, [FromBody] ReprogramarCitaRequest cita)
        {
            CitaResponse citaActualizada = _citaService.ReprogramarCita(id, cita);
            return Ok(citaActualizada);
        }

        [HttpPut("completar/{id}")]
        public ActionResult<CitaResponse> CompletarCita(long id, [FromBody] CompletarCitaRequest cita)
        {
            CitaResponse citaCompletada = _citaService.CompletarCita(id, cita);
            return Ok(citaCompletada);
        }
    }
}
