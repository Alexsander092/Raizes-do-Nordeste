using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioPagamento
    {
        Task<Pagamento?> ObterPorPedidoIdAsync(int pedidoId);
        Task AdicionarAsync(Pagamento pagamento);
        Task<bool> SalvarAlteracoesAsync();
    }
}
