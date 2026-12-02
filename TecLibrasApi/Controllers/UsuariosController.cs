using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TecLibrasApi.Services;
using TecLibrasApi.Domain.Common;
using TecLibrasApi.DTOs;

namespace TecLibrasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // /api/usuarios
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // Botão 1 (Padrão): Solicitações pendentes de intérpretes
        [HttpGet("pendentes")]
        public async Task<ActionResult<Result<IEnumerable<UsuarioResponseDto>>>> GetSolicitacoesPendentes()
        {
            var resultado = await _usuarioService.ListarSolicitacoesPendentesAsync();
            return Ok(resultado);
        }

        // Botão 2: Todos os usuários (diferenciando Aluno e Intérprete via 'perfil' e 'tipoExibicao')
        [HttpGet]
        public async Task<ActionResult<Result<IEnumerable<UsuarioResponseDto>>>> GetTodosUsuarios()
        {
            var resultado = await _usuarioService.ListarTodosUsuariosAsync();
            return Ok(resultado);
        }

        // Aprovar solicitação
        [HttpPut("{id}/aprovar")]
        public async Task<ActionResult<Result>> AprovarInterprete(int id)
        {
            var resultado = await _usuarioService.ResponderSolicitacaoInterpreteAsync(id, true);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        // Recusar solicitação
        [HttpPut("{id}/recusar")]
        public async Task<ActionResult<Result>> RecusarInterprete(int id)
        {
            var resultado = await _usuarioService.ResponderSolicitacaoInterpreteAsync(id, false);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }
    }
}