using Gestao_Atendimento_Api.Interfaces;
using Gestao_Atendimento_Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gestao_Atendimento_Api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AtendimentoController : ControllerBase
    {
        private readonly IAtendimentoRepsitory _atendimentoRepsitory;
        public AtendimentoController(IAtendimentoRepsitory atendimentoRepsitory)
        {
            _atendimentoRepsitory = atendimentoRepsitory;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Atendimento>>> GetAllAsync()
        {
            var atendimento = await _atendimentoRepsitory.GetAllAsync();
            return Ok(atendimento);
        }
    }
}
