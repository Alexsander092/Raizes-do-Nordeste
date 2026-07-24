using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioEstoque
    {
        Task<Estoque?> ObterPorUnidadeEProdutoAsync(int unidadeId, int produtoId);
        Task<List<Estoque>> ObterPorUnidadeAsync(int unidadeId);
        Task AdicionarAsync(Estoque estoque);
        Task AtualizarAsync(Estoque estoque);
        Task<bool> SalvarAlteracoesAsync();
    }
}
