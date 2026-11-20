using BancoAula.API;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Banco_Aula.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BancoController : ControllerBase
    {
        private readonly BancoContext _context;

        public BancoController(BancoContext context)
        {
            _context = context;
        }

        // Exemplo: GET api/Banco/contas
        [HttpGet("contas")]
        public async Task<IActionResult> ListarContas()
        {
            var contas = await _context.Contas.ToListAsync();
            return Ok(contas);
        }

        // Exemplo: POST api/Banco/contas
        [HttpPost("contas")]
        public async Task<IActionResult> CriarConta([FromBody] Conta conta)
        {
            _context.Contas.Add(conta);
            await _context.SaveChangesAsync();
            return Ok(conta);
        }
    }
}