using ClinicaAPI.Dtos.Medico;
using ClinicaAPI.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        private readonly IMedicoService _medicoService;

        public MedicoController(IMedicoService medicoService)
        {
            _medicoService = medicoService;
        }

        [HttpGet]
        public ActionResult<List<MedicoResponse>> GetAllMedicos()
        {
            List<MedicoResponse> medicos = _medicoService.GetMedicos();
            return Ok(medicos);
        }
        [HttpGet("{id}")]
        public ActionResult<MedicoResponse> GetMedicoById(long id)
        {
                MedicoResponse medico = _medicoService.getMedicoById(id);
                return Ok(medico);
        }

        [HttpPost]
        public ActionResult<MedicoResponse> CreateMedico([FromBody] MedicoRequest medicoRequest)
        {
            MedicoResponse medicoCreado = _medicoService.createMedico(medicoRequest);
            return Created("", medicoCreado);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteMedico(long id)
        {
            _medicoService.deleteMedico(id);
            return NoContent();
        }
    }
}
