using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TecLibrasApi.Data;
using TecLibrasApi.Domain.Common;
using TecLibrasApi.DTOs;

namespace TecLibrasApi.Services
{
    public class SinalService : ISinalService
    {
        private readonly ISinalRepository _sinalRepository;

        public SinalService(ISinalRepository sinalRepository)
        {
            _sinalRepository = sinalRepository;
        }

        public async Task<Result<IEnumerable<SinalResponseDto>>> ObterTodosAsync()
        {
            var sinais = await _sinalRepository.ObterTodosAsync();
            return Result<IEnumerable<SinalResponseDto>>.Ok(sinais, "Sinais carregados com sucesso.");
        }

        public async Task<Result<SinalResponseDto>> ObterPorIdAsync(int id)
        {
            if (id <= 0)
                return Result<SinalResponseDto>.Falha("ID do sinal inválido.");

            var sinal = await _sinalRepository.ObterPorIdAsync(id);
            if (sinal == null)
                return Result<SinalResponseDto>.Falha("Sinal não encontrado.");

            return Result<SinalResponseDto>.Ok(sinal, "Sinal encontrado.");
        }

        public async Task<Result<int>> AdicionarAsync(SalvarSinalDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TermoTi))
                return Result<int>.Falha("O termo de TI é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.VideoUrl))
                return Result<int>.Falha("A URL do vídeo é obrigatória.");

            if (dto.ImagemArquivo == null || dto.ImagemArquivo.Length == 0)
                return Result<int>.Falha("A imagem principal é obrigatória.");

            try
            {
                var idGerado = await _sinalRepository.AdicionarAsync(dto);
                return Result<int>.Ok(idGerado, "Sinal cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                return Result<int>.Falha(ex.Message);
            }
        }

        public async Task<Result> AtualizarAsync(int id, SalvarSinalDto dto)
        {
            if (id <= 0)
                return Result.Falha("ID do sinal inválido.");

            if (string.IsNullOrWhiteSpace(dto.TermoTi))
                return Result.Falha("O termo de TI é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.VideoUrl))
                return Result.Falha("A URL do vídeo é obrigatória.");

            var atualizado = await _sinalRepository.AtualizarAsync(id, dto);
            if (!atualizado)
                return Result.Falha("Sinal não encontrado para atualização.");

            return Result.Ok("Sinal atualizado com sucesso!");
        }

        public async Task<Result> ExcluirAsync(int id)
        {
            if (id <= 0)
                return Result.Falha("ID do sinal inválido.");

            var excluido = await _sinalRepository.ExcluirAsync(id);
            if (!excluido)
                return Result.Falha("Sinal não encontrado para exclusão.");

            return Result.Ok("Sinal excluído com sucesso!");
        }
    }
}