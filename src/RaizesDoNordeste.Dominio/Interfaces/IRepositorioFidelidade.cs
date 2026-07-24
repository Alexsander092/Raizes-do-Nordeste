using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioFidelidade
    {
        Task<Fidelidade?> ObterPorUsuarioIdAsync(int usuarioId);
        Task<List<HistoricoFidelidade>> ObterHistoricoPorFidelidadeIdAsync(int fidelidadeId);
        Task AdicionarAsync(Fidelidade fidelidade);
        Task AdicionarHistoricoAsync(HistoricoFidelidade historico);
        Task AtualizarAsync(Fidelidade fidelidade);
        Task<bool> SalvarAlteracoesAsync();
    }
}
