using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TecLibrasApi.DTOs;
using TecLibrasApi.Services;
using TecLibrasApi.Domain.Common;

namespace TecLibrasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // /api/auth
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastroUsuarioDto dto)
        {
            if (!ModelState.IsValid)
            {
            var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return BadRequest(Result.Falha("Dados de cadastro inválidos.", erros));
            }

            var resultado = await _usuarioService.CadastrarAsync(dto);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(Result.Falha("Dados de login inválidos.", erros));
            }

            var resultado = await _usuarioService.LoginAsync(dto);
            if (!resultado.Sucesso)
                return Unauthorized(resultado);

            return Ok(resultado);
        }

        [HttpPut("trocar-senha")]
        public async Task<IActionResult> TrocarSenha([FromBody] TrocarSenhaDto dto)
        {
            if (!ModelState.IsValid)
            {
            var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return BadRequest(Result.Falha("Dados inválidos para troca de senha.", erros));
            }

            var resultado = await _usuarioService.TrocarSenhaAsync(dto);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpGet("verificar-email")]
        public async Task<IActionResult> VerificarEmail([FromQuery] string email)
        {
            var resultado = await _usuarioService.VerificarEmailCadastradoAsync(email);
            if (!resultado.Sucesso)
                return NotFound(resultado);

            return Ok(resultado);
        }

        [HttpPut("redefinir-senha")]
        public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaDto dto)
        {
            if (!ModelState.IsValid)
            {
            var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return BadRequest(Result.Falha("Dados inválidos para redefinição de senha.", erros));
            }

            var resultado = await _usuarioService.RedefinirSenhaEsquecidaAsync(dto);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpPost("google")]
        public async Task<IActionResult> LoginGoogle([FromBody] LoginGoogleDto dto)
        {
            if (!ModelState.IsValid)
            {
                var erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(Result.Falha("Dados inválidos do login Google.", erros));
            }

            var resultado = await _usuarioService.LoginComGoogleAsync(dto);
            if (!resultado.Sucesso)
                return BadRequest(resultado);

            return Ok(resultado);
        }
    }
}