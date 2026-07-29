using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioProduto : IRepositorioProduto
    {
        private readonly AppDbContext _contexto;

        public RepositorioProduto(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            return await _contexto.Produtos.FindAsync(id);
        }

        public async Task<List<Produto>> ObterTodosPaginadoAsync(string? categoria, int pagina, int tamanhoPagina)
        {
            var query = _contexto.Produtos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                query = query.Where(p => p.Categoria.ToLower() == categoria.ToLower());
            }

            return await query
                .OrderBy(p => p.Nome)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public async Task<int> ObterTotalItensAsync(string? categoria)
        {
            var query = _contexto.Produtos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                query = query.Where(p => p.Categoria.ToLower() == categoria.ToLower());
            }

            return await query.CountAsync();
        }

        public async Task AdicionarAsync(Produto produto)
        {
            await _contexto.Produtos.AddAsync(produto);
        }

        public Task AtualizarAsync(Produto produto)
        {
            _contexto.Produtos.Update(produto);
            return Task.CompletedTask;
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
