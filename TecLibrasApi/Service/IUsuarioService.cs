using System.Collections.Generic;
using System.Threading.Tasks;
using TecLibrasApi.Domain.Common;
using TecLibrasApi.DTOs;

namespace TecLibrasApi.Services
{
    public interface IUsuarioService
    {
        Task<Result<UsuarioResponseDto>> CadastrarAsync(CadastroUsuarioDto dto);
        Task<Result<UsuarioResponseDto>> LoginAsync(LoginDto dto);
        Task<Result> TrocarSenhaAsync(TrocarSenhaDto dto);
        Task<Result<IEnumerable<UsuarioResponseDto>>> ListarSolicitacoesPendentesAsync();
        Task<Result<IEnumerable<UsuarioResponseDto>>> ListarTodosUsuariosAsync();
        Task<Result> ResponderSolicitacaoInterpreteAsync(int idUsuario, bool aprovar);
        Task<Result> VerificarEmailCadastradoAsync(string email);
        Task<Result> RedefinirSenhaEsquecidaAsync(RedefinirSenhaDto dto);
        Task<Result<UsuarioResponseDto>> LoginComGoogleAsync(LoginGoogleDto dto);
    }

}