using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Aplicacao.Servicos;
using RaizesDoNordeste.Dominio.Interfaces;
using RaizesDoNordeste.Infraestrutura.Dados;
using RaizesDoNordeste.Infraestrutura.Repositorios;

namespace RaizesDoNordeste.API.Extensoes
{
    public static class ConfiguracaoServicos
    {
        public static IServiceCollection AdicionarServicosDoSistema(this IServiceCollection servicos, IConfiguration configuracao)
        {
            var stringConexao = configuracao.GetConnectionString("DefaultConnection") ?? "Data Source=raizesdonordeste.db";
            servicos.AddDbContext<AppDbContext>(opcoes => opcoes.UseSqlite(stringConexao));

            servicos.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
            servicos.AddScoped<IRepositorioProduto, RepositorioProduto>();
            servicos.AddScoped<IRepositorioUnidade, RepositorioUnidade>();
            servicos.AddScoped<IRepositorioEstoque, RepositorioEstoque>();
            servicos.AddScoped<IRepositorioPedido, RepositorioPedido>();
            servicos.AddScoped<IRepositorioPagamento, RepositorioPagamento>();
            servicos.AddScoped<IRepositorioFidelidade, RepositorioFidelidade>();
            servicos.AddScoped<IRepositorioLogAuditoria, RepositorioLogAuditoria>();

            servicos.AddScoped<IServicoAutenticacao, ServicoAutenticacao>();
            servicos.AddScoped<IServicoPedido, ServicoPedido>();
            servicos.AddScoped<IServicoPagamentoMock, ServicoPagamentoMock>();
            servicos.AddScoped<IServicoProduto, ServicoProduto>();
            servicos.AddScoped<IServicoEstoque, ServicoEstoque>();
            servicos.AddScoped<IServicoFidelidade, ServicoFidelidade>();
            servicos.AddScoped<IServicoUnidade, ServicoUnidade>();
            servicos.AddScoped<IServicoAuditoria, ServicoAuditoria>();

            return servicos;
        }
    }
}
