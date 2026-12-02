using System.Collections.Generic;
using System.Threading.Tasks;
using TecLibrasApi.Domain.Common;
using TecLibrasApi.DTOs;

namespace TecLibrasApi.Services
{
    public interface ISinalService
    {
        Task<Result<IEnumerable<SinalResponseDto>>> ObterTodosAsync();
        Task<Result<SinalResponseDto>> ObterPorIdAsync(int id);
        Task<Result<int>> AdicionarAsync(SalvarSinalDto dto);
        Task<Result> AtualizarAsync(int id, SalvarSinalDto dto);
        Task<Result> ExcluirAsync(int id);
    }
}