using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Enums;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioPedido : IRepositorioPedido
    {
        private readonly AppDbContext _contexto;

        public RepositorioPedido(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Pedido?> ObterPorIdAsync(int id)
        {
            return await _contexto.Pedidos.FindAsync(id);
        }

        public async Task<Pedido?> ObterPorIdComItensAsync(int id)
        {
            return await _contexto.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .Include(p => p.Unidade)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Pedido>> ObterTodosPaginadoAsync(int? usuarioId, CanalPedido? canal, StatusPedido? status, int pagina, int tamanhoPagina)
        {
            var query = _contexto.Pedidos.AsQueryable();

            if (usuarioId.HasValue)
            {
                query = query.Where(p => p.UsuarioId == usuarioId.Value);
            }

            if (canal.HasValue)
            {
                query = query.Where(p => p.CanalPedido == canal.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            return await query
                .OrderByDescending(p => p.CriadoEm)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public async Task<int> ObterTotalItensAsync(int? usuarioId, CanalPedido? canal, StatusPedido? status)
        {
            var query = _contexto.Pedidos.AsQueryable();

            if (usuarioId.HasValue)
            {
                query = query.Where(p => p.UsuarioId == usuarioId.Value);
            }

            if (canal.HasValue)
            {
                query = query.Where(p => p.CanalPedido == canal.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            return await query.CountAsync();
        }

        public async Task AdicionarAsync(Pedido pedido)
        {
            await _contexto.Pedidos.AddAsync(pedido);
        }

        public Task AtualizarAsync(Pedido pedido)
        {
            _contexto.Pedidos.Update(pedido);
            return Task.CompletedTask;
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
