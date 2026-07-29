using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioEstoque : IRepositorioEstoque
    {
        private readonly AppDbContext _contexto;

        public RepositorioEstoque(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Estoque?> ObterPorUnidadeEProdutoAsync(int unidadeId, int produtoId)
        {
            return await _contexto.Estoques
                .FirstOrDefaultAsync(e => e.UnidadeId == unidadeId && e.ProdutoId == produtoId);
        }

        public async Task<List<Estoque>> ObterPorUnidadeAsync(int unidadeId)
        {
            return await _contexto.Estoques
                .Include(e => e.Produto)
                .Where(e => e.UnidadeId == unidadeId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Estoque estoque)
        {
            await _contexto.Estoques.AddAsync(estoque);
        }

        public Task AtualizarAsync(Estoque estoque)
        {
            _contexto.Estoques.Update(estoque);
            return Task.CompletedTask;
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
