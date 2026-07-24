using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioPedido
    {
        Task<Pedido?> ObterPorIdAsync(int id);
        Task<Pedido?> ObterPorIdComItensAsync(int id);
        Task<List<Pedido>> ObterTodosPaginadoAsync(int? usuarioId, CanalPedido? canal, StatusPedido? status, int pagina, int tamanhoPagina);
        Task<int> ObterTotalItensAsync(int? usuarioId, CanalPedido? canal, StatusPedido? status);
        Task AdicionarAsync(Pedido pedido);
        Task AtualizarAsync(Pedido pedido);
        Task<bool> SalvarAlteracoesAsync();
    }
}
