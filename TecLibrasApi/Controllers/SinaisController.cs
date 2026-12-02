using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TecLibrasApi.Data;
using TecLibrasApi.DTOs;
using TecLibrasApi.Domain.Common;

namespace TecLibrasApi.Controllers // Ajuste para o namespace do seu projeto
{
    [ApiController]
    [Route("api/[controller]")] // A URL ficará: /api/sinais
    public class SinaisController : ControllerBase
    {
        private readonly ISinalRepository _repository;

        // Injeção de dependência do repositório
        public SinaisController(ISinalRepository repository)
        {
            _repository = repository;
        }

        // ==========================================
        // 1. GET: api/sinais (Buscar todos)
        // ==========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SinalResponseDto>>> GetTodos()
        {
            var sinais = await _repository.ObterTodosAsync();
            return Ok(Result<IEnumerable<SinalResponseDto>>.Ok(sinais, "Sinais carregados com sucesso.")); // Retorna 200 OK com a lista de sinais
        }

        // ==========================================
        // 2. GET: api/sinais/{id} (Buscar por ID)
        // ==========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<SinalResponseDto>> GetPorId(int id)
        {
            var sinal = await _repository.ObterPorIdAsync(id);
            
            if (sinal == null)
            {
                return NotFound(Result<SinalResponseDto>.Falha("Sinal não encontrado.")); // Retorna 404 Not Found
            }

            return Ok(Result<SinalResponseDto>.Ok(sinal, "Sinal encontrado.")); // Retorna 200 OK com o sinal
        }

        // ==========================================
        // 3. POST: api/sinais (Cadastrar)
        // ==========================================
        [HttpPost]
        public async Task<ActionResult> Cadastrar([FromForm] SalvarSinalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(Result.Falha("Dados inválidos para cadastro do sinal.", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList())); // Retorna 400 Bad Request se faltar vídeo, imagem, etc.
            }
            try
            {
                var idGerado = await _repository.AdicionarAsync(dto);
                
                return CreatedAtAction(nameof(GetPorId), new { id = idGerado }, Result<int>.Ok(idGerado, "Sinal cadastrado com sucesso!"));
            }
            catch (ArgumentException ex)
            {
                // Captura a mensagem de que a imagem principal é obrigatória e retorna 400 com texto claro
                return BadRequest(Result.Falha(ex.Message));
            }
        }

        // ==========================================
        // 4. PUT: api/sinais/{id} (Atualizar)
        // ==========================================
        [HttpPut("{id}")]
        public async Task<ActionResult> Atualizar(int id, [FromForm] SalvarSinalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(Result.Falha("Dados inválidos para atualização do sinal.", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var atualizado = await _repository.AtualizarAsync(id, dto);

            if (!atualizado)
            {
                return NotFound(Result.Falha("Sinal não encontrado para atualização."));
            }

            return NoContent(); // Retorna 204 No Content (sucesso sem corpo de resposta)
        }

         // ==========================================
        // 5. DELETE: api/sinais/{id} (Excluir)
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<ActionResult> Excluir(int id)
        {
            var excluido = await _repository.ExcluirAsync(id);

            if (!excluido)
            {
                return NotFound(Result.Falha("Sinal não encontrado para exclusão."));
            }

            return NoContent(); // Retorna 204 No Content
        }
    }
}