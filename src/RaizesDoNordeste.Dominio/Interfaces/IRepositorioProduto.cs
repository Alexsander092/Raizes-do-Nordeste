using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioProduto
    {
        Task<Produto?> ObterPorIdAsync(int id);
        Task<List<Produto>> ObterTodosPaginadoAsync(string? categoria, int pagina, int tamanhoPagina);
        Task<int> ObterTotalItensAsync(string? categoria);
        Task AdicionarAsync(Produto produto);
        Task AtualizarAsync(Produto produto);
        Task<bool> SalvarAlteracoesAsync();
    }
}
