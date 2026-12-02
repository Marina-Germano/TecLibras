using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TecLibrasApi.Data;
using TecLibrasApi.Domain.Common;
using TecLibrasApi.Domain.Models;
using TecLibrasApi.DTOs;

namespace TecLibrasApi.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private const string MARCADOR_SOLICITACAO = "SOLICITACAO_INTERPRETE";

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Result<UsuarioResponseDto>> CadastrarAsync(CadastroUsuarioDto dto)
        {
            if (dto.Senha != dto.ConfirmarSenha)
                return Result<UsuarioResponseDto>.Falha("As senhas informadas não correspondem.");

            var existente = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (existente != null)
                return Result<UsuarioResponseDto>.Falha("Este e-mail já está cadastrado.");

            var tipoNormalizado = dto.TipoLogin.Trim().ToUpper();
            bool solicitouInterprete = tipoNormalizado == "INTERPRETE" || tipoNormalizado == "INTÉRPRETE";

            var novoUsuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim().ToLower(),
                // Gera hash seguro com Salt automático
                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                // Todos iniciam como USUARIO (apenas visualizam até o ADM aprovar)
                Perfil = "USUARIO",
                TokenRecuperacao = solicitouInterprete ? MARCADOR_SOLICITACAO : null,
                DataCriacao = DateTime.Now
            };

            await _usuarioRepository.AdicionarAsync(novoUsuario);

            var msg = solicitouInterprete
                ? "Cadastro realizado! Sua solicitação de acesso como intérprete foi enviada ao administrador."
                : "Cadastro realizado com sucesso!";

            return Result<UsuarioResponseDto>.Ok(MapearParaDto(novoUsuario), msg);
        }

        public async Task<Result<UsuarioResponseDto>> LoginAsync(LoginDto dto)
        {
            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (usuario == null || string.IsNullOrEmpty(usuario.Senha))
                return Result<UsuarioResponseDto>.Falha("E-mail ou senha inválidos.");

            // Compatibilidade: se o admin inicial no banco ainda estiver com texto puro 'admin',
            // verifica direto e já converte para hash seguro no primeiro login
            bool senhaValida;
            if (!usuario.Senha.StartsWith("$2"))
            {
                senhaValida = usuario.Senha == dto.Senha;
                if (senhaValida)
                {
                    usuario.Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
                    await _usuarioRepository.AtualizarAsync(usuario);
                }
            }
            else
            {
                senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha);
            }

            if (!senhaValida)
                return Result<UsuarioResponseDto>.Falha("E-mail ou senha inválidos.");

            return Result<UsuarioResponseDto>.Ok(MapearParaDto(usuario), "Login realizado com sucesso.");
        }

        public async Task<Result> TrocarSenhaAsync(TrocarSenhaDto dto)
        {
            if (dto.NovaSenha != dto.ConfirmarNovaSenha)
                return Result.Falha("A nova senha e a confirmação não correspondem.");

            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (usuario == null || string.IsNullOrEmpty(usuario.Senha))
                return Result.Falha("Usuário não encontrado.");

            bool senhaAtualCorreta = usuario.Senha.StartsWith("$2")
                ? BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, usuario.Senha)
                : usuario.Senha == dto.SenhaAtual;

            if (!senhaAtualCorreta)
                return Result.Falha("A senha atual está incorreta.");

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
            await _usuarioRepository.AtualizarAsync(usuario);

            return Result.Ok("Senha alterada com sucesso!");
        }

        public async Task<Result<IEnumerable<UsuarioResponseDto>>> ListarSolicitacoesPendentesAsync()
        {
            var pendentes = await _usuarioRepository.ObterSolicitacoesPendentesAsync();
            var lista = pendentes.Select(MapearParaDto);
            return Result<IEnumerable<UsuarioResponseDto>>.Ok(lista);
        }

        public async Task<Result<IEnumerable<UsuarioResponseDto>>> ListarTodosUsuariosAsync()
        {
            var todos = await _usuarioRepository.ObterTodosAsync();
            // Filtra para listar Alunos e Intérpretes (ocultando o próprio ADM da lista de gestão)
            var lista = todos
                .Where(u => u.Perfil != "ADM")
                .Select(MapearParaDto);

            return Result<IEnumerable<UsuarioResponseDto>>.Ok(lista);
        }

        public async Task<Result> ResponderSolicitacaoInterpreteAsync(int idUsuario, bool aprovar)
        {
            var usuario = await _usuarioRepository.ObterPorIdAsync(idUsuario);
            if (usuario == null)
                return Result.Falha("Usuário não encontrado.");

            if (usuario.Perfil == "ADM")
                return Result.Falha("Não é permitido alterar o perfil do administrador.");

            if (aprovar)
            {
                usuario.Perfil = "INTÉRPRETE";
                usuario.TokenRecuperacao = null;
                await _usuarioRepository.AtualizarAsync(usuario);
                return Result.Ok($"Acesso de intérprete aprovado para {usuario.Nome}.");
            }
            else
            {
                usuario.Perfil = "USUARIO";
                usuario.TokenRecuperacao = null;
                await _usuarioRepository.AtualizarAsync(usuario);
                return Result.Ok($"Solicitação de {usuario.Nome} recusada. O usuário permanece como Aluno.");
            }
        }

        private static UsuarioResponseDto MapearParaDto(Usuario u)
        {
            bool pendente = u.Perfil == "USUARIO" && u.TokenRecuperacao == MARCADOR_SOLICITACAO;

            string tipoExibicao = u.Perfil switch
            {
                "ADM" => "Administrador",
                "INTÉRPRETE" => "Intérprete",
                _ => pendente ? "Aluno (Aguardando Aprovação de Intérprete)" : "Aluno"
            };

            return new UsuarioResponseDto
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                Perfil = u.Perfil,
                TipoExibicao = tipoExibicao,
                SolicitacaoPendente = pendente,
                DataCriacao = u.DataCriacao
            };
        }

        public async Task<Result> VerificarEmailCadastradoAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result.Falha("Informe um e-mail.");

            var usuario = await _usuarioRepository.ObterPorEmailAsync(email);
            if (usuario == null)
                return Result.Falha("E-mail não cadastrado.");

            return Result.Ok("E-mail localizado.");
        }

        public async Task<Result> RedefinirSenhaEsquecidaAsync(RedefinirSenhaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NovaSenha) || dto.NovaSenha.Length < 6)
                return Result.Falha("A senha deve ter no mínimo 6 caracteres.");

            if (dto.NovaSenha != dto.ConfirmarNovaSenha)
                return Result.Falha("As senhas informadas não correspondem.");

            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (usuario == null)
                return Result.Falha("E-mail não cadastrado.");

            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
            usuario.TokenRecuperacao = null;
            await _usuarioRepository.AtualizarAsync(usuario);

            return Result.Ok("Senha redefinida com sucesso! Já pode entrar com a nova senha.");
        }

        public async Task<Result<UsuarioResponseDto>> LoginComGoogleAsync(LoginGoogleDto dto)
        {
            var emailNormalizado = dto.Email.Trim().ToLower();
            var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);

            if (usuario == null)
            {
                // Primeiro acesso com Google: cria o usuário no MySQL como Aluno ('USUARIO')
                usuario = new Usuario
                {
                    Nome = dto.Nome.Trim(),
                    Email = emailNormalizado,
                    Senha = null, // Tabela permite NULL para login via Google
                    IdGoogle = dto.IdGoogle.Trim(),
                    AvatarUrl = dto.AvatarUrl,
                    Perfil = "USUARIO",
                    DataCriacao = DateTime.Now
                };

                await _usuarioRepository.AdicionarAsync(usuario);
            }
            else
            {
                // Usuário já existia: vincula/atualiza o IdGoogle e a foto caso ainda não tenha
                bool precisaAtualizar = false;

                if (string.IsNullOrEmpty(usuario.IdGoogle))
                {
                    usuario.IdGoogle = dto.IdGoogle.Trim();
                    precisaAtualizar = true;
                }

                if (!string.IsNullOrEmpty(dto.AvatarUrl) && usuario.AvatarUrl != dto.AvatarUrl)
                {
                    usuario.AvatarUrl = dto.AvatarUrl;
                    precisaAtualizar = true;
                }

                if (precisaAtualizar)
                {
                    await _usuarioRepository.AtualizarAsync(usuario);
                }
            }

            return Result<UsuarioResponseDto>.Ok(
                MapearParaDto(usuario),
                "Login com Google realizado com sucesso!"
            );
        }
    }
}