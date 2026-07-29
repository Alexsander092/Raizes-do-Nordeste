using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioUnidade : IRepositorioUnidade
    {
        private readonly AppDbContext _contexto;

        public RepositorioUnidade(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Unidade?> ObterPorIdAsync(int id)
        {
            return await _contexto.Unidades.FindAsync(id);
        }

        public async Task<List<Unidade>> ObterTodasAtivasAsync()
        {
            return await _contexto.Unidades
                .Where(u => u.Ativa)
                .OrderBy(u => u.Nome)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Unidade unidade)
        {
            await _contexto.Unidades.AddAsync(unidade);
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
