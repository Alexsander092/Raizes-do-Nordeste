using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Dominio.Interfaces
{
    public interface IRepositorioLogAuditoria
    {
        Task AdicionarAsync(LogAuditoria log);
        Task<List<LogAuditoria>> ObterTodosAsync();
        Task<bool> SalvarAlteracoesAsync();
    }
}
