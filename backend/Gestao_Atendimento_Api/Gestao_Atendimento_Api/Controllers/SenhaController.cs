using Gestao_Atendimento_Api.Interfaces;
using Gestao_Atendimento_Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gestao_Atendimento_Api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class SenhaController : ControllerBase
    {
        private readonly ISenhaRepository _senhaRepository;

        public SenhaController(ISenhaRepository senhaRepository)
        {
            _senhaRepository = senhaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Senha>>> GetAllAsync()
        {
            var senha = await _senhaRepository.GetAllAsync();
            return Ok(senha);
        }
    }
}
