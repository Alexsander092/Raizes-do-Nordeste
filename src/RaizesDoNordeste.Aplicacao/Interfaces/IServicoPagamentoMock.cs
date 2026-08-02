using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoPagamentoMock
    {
        Task<PagamentoResposta> ProcessarPagamentoAsync(
            ProcessarPagamentoRequisicao requisicao,
            int usuarioId,
            string perfilUsuario);
        Task<PagamentoResposta> ObterPagamentoPorPedidoIdAsync(int pedidoId, int usuarioId, string perfilUsuario);
    }
}
