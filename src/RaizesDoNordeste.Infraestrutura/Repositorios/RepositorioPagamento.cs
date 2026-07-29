using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioPagamento : IRepositorioPagamento
    {
        private readonly AppDbContext _contexto;

        public RepositorioPagamento(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Pagamento?> ObterPorPedidoIdAsync(int pedidoId)
        {
            return await _contexto.Pagamentos
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
        }

        public async Task AdicionarAsync(Pagamento pagamento)
        {
            await _contexto.Pagamentos.AddAsync(pagamento);
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
