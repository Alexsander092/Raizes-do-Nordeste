using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioLogAuditoria : IRepositorioLogAuditoria
    {
        private readonly AppDbContext _contexto;

        public RepositorioLogAuditoria(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task AdicionarAsync(LogAuditoria log)
        {
            await _contexto.LogsAuditoria.AddAsync(log);
        }

        public async Task<List<LogAuditoria>> ObterTodosAsync()
        {
            return await _contexto.LogsAuditoria
                .Include(l => l.Usuario)
                .OrderByDescending(l => l.CriadoEm)
                .ToListAsync();
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
