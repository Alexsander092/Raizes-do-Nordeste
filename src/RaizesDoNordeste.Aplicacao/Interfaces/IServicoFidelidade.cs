using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoFidelidade
    {
        Task<FidelidadeResposta> ObterSaldoAsync(int usuarioId);
        Task<List<HistoricoFidelidadeResposta>> ObterHistoricoAsync(int usuarioId);
        Task<FidelidadeResposta> ResgatarPontosAsync(ResgatarPontosRequisicao requisicao, int usuarioId);
    }
}
