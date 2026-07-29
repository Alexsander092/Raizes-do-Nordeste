using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using System.Threading.Tasks;

namespace RaizesDoNordeste.Infraestrutura.Repositorios
{
    public class RepositorioUsuario : IRepositorioUsuario
    {
        private readonly AppDbContext _contexto;

        public RepositorioUsuario(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<Usuario?> ObterPorIdAsync(int id)
        {
            return await _contexto.Usuarios.FindAsync(id);
        }

        public async Task<Usuario?> ObterPorEmailAsync(string email)
        {
            return await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AdicionarAsync(Usuario usuario)
        {
            await _contexto.Usuarios.AddAsync(usuario);
        }

        public Task AtualizarAsync(Usuario usuario)
        {
            _contexto.Usuarios.Update(usuario);
            return Task.CompletedTask;
        }

        public async Task<bool> SalvarAlteracoesAsync()
        {
            return await _contexto.SaveChangesAsync() > 0;
        }
    }
}
