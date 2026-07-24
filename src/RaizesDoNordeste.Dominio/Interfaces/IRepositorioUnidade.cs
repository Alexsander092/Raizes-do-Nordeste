using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioUnidade
    {
        Task<Unidade?> ObterPorIdAsync(int id);
        Task<List<Unidade>> ObterTodasAtivasAsync();
        Task AdicionarAsync(Unidade unidade);
        Task<bool> SalvarAlteracoesAsync();
    }
}
