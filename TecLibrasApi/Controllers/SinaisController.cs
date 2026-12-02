using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TecLibrasApi.Domain.Common;
using TecLibrasApi.DTOs;
using TecLibrasApi.Services;

namespace TecLibrasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // /api/sinais
    public class SinaisController : ControllerBase
    {
        private readonly ISinalService _sinalService;

        public SinaisController(ISinalService sinalService)
        {
            _sinalService = sinalService;
        }

        // 1. GET: api/sinais
        [HttpGet]
        public async Task<ActionResult<Result<IEnumerable<SinalResponseDto>>>> GetTodos()
        {
            var resultado = await _sinalService.ObterTodosAsync();
            return Ok(resultado);
        }

        // 2. GET: api/sinais/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Result<SinalResponseDto>>> GetPorId(int id)
        {
            var resultado = await _sinalService.ObterPorIdAsync(id);
            if (!resultado.Sucesso)
                return NotFound(resultado);

            return Ok(resultado);
        }

        // 3. POST: api/sinais
        [HttpPost]
        public async Task<ActionResult<Result<int>>> Cadastrar([FromForm] SalvarSinalDto dto)
        {
            if (!ModelState.IsValid)
            {
                var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(Result<int>.Falha("Dados inválidos para cadastro do sinal.", erros));
            }

            var resultado = await _sinalService.AdicionarAsync(dto);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return CreatedAtAction(nameof(GetPorId), new { id = resultado.Dados }, resultado);
        }

        // 4. PUT: api/sinais/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<Result>> Atualizar(int id, [FromForm] SalvarSinalDto dto)
        {
            if (!ModelState.IsValid)
            {
                var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(Result.Falha("Dados inválidos para atualização do sinal.", erros));
            }

            var resultado = await _sinalService.AtualizarAsync(id, dto);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        // 5. DELETE: api/sinais/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<Result>> Excluir(int id)
        {
            var resultado = await _sinalService.ExcluirAsync(id);
            if (!resultado.Sucesso)
                return NotFound(resultado);

            return Ok(resultado);
        }
    }
}