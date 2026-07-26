using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoAuditoria
    {
        Task RegistrarLogAsync(int usuarioId, string acao, string entidade, int entidadeId, object detalhes);
        Task<List<LogAuditoriaResposta>> ObterTodosLogsAsync();
    }
}
