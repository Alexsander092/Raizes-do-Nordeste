using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoPedido
    {
        Task<PedidoResposta> CriarPedidoAsync(CriarPedidoRequisicao requisicao, int usuarioId);
        Task<PaginacaoResposta<PedidoResposta>> ObterPedidosPaginadoAsync(int? usuarioId, CanalPedido? canal, StatusPedido? status, int pagina, int tamanhoPagina);
        Task<PedidoResposta> ObterPorIdAsync(int id, int usuarioId, string perfilUsuario);
        Task<PedidoResposta> AtualizarStatusAsync(int id, StatusPedido novoStatus, int usuarioId);
        Task<PedidoResposta> CancelarPedidoAsync(int id, int usuarioId, string perfilUsuario);
    }
}
