using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioFidelidade : IRepositorioFidelidade
    {
        private readonly AppDbContext _contexto;

        public RepositorioFidelidade(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Fidelidade?> ObterPorUsuarioIdAsync(int usuarioId)
        {
            return await _contexto.Fidelidades
                .FirstOrDefaultAsync(f => f.UsuarioId == usuarioId);
        }

        public async Task<List<HistoricoFidelidade>> ObterHistoricoPorFidelidadeIdAsync(int fidelidadeId)
        {
            return await _contexto.HistoricosFidelidade
                .Where(h => h.FidelidadeId == fidelidadeId)
                .OrderByDescending(h => h.CriadoEm)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Fidelidade fidelidade)
        {
            await _contexto.Fidelidades.AddAsync(fidelidade);
        }

        public async Task AdicionarHistoricoAsync(HistoricoFidelidade historico)
        {
            await _contexto.HistoricosFidelidade.AddAsync(historico);
        }

        public Task AtualizarAsync(Fidelidade fidelidade)
        {
            _contexto.Fidelidades.Update(fidelidade);
            return Task.CompletedTask;
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
