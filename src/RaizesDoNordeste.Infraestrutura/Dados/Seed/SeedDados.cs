using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Enums;
using System;
using System.Collections.Generic;

namespace RaizesDoNordeste.Infraestrutura.Dados.Seed
{
    public static class SeedDados
    {
        public static void Alimentar(ModelBuilder builder)
        {
            var hashAdmin = BCrypt.Net.BCrypt.HashPassword("Admin@123");
            var hashGerente = BCrypt.Net.BCrypt.HashPassword("Gerente@123");
            var hashAtendente = BCrypt.Net.BCrypt.HashPassword("Atendente@123");
            var hashCozinha = BCrypt.Net.BCrypt.HashPassword("Cozinha@123");
            var hashCliente = BCrypt.Net.BCrypt.HashPassword("Cliente@123");

            builder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Nome = "Admin Raízes", Email = "admin@raizes.com", SenhaHash = hashAdmin, Perfil = PerfilUsuario.ADMIN, ConsentimentoLgpd = true, DataConsentimento = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime(), CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Usuario { Id = 2, Nome = "Gerente Raízes", Email = "gerente@raizes.com", SenhaHash = hashGerente, Perfil = PerfilUsuario.GERENTE, ConsentimentoLgpd = true, DataConsentimento = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime(), CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Usuario { Id = 3, Nome = "Atendente Raízes", Email = "atendente@raizes.com", SenhaHash = hashAtendente, Perfil = PerfilUsuario.ATENDENTE, ConsentimentoLgpd = true, DataConsentimento = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime(), CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Usuario { Id = 4, Nome = "Cozinheiro Raízes", Email = "cozinha@raizes.com", SenhaHash = hashCozinha, Perfil = PerfilUsuario.COZINHA, ConsentimentoLgpd = true, DataConsentimento = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime(), CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Usuario { Id = 5, Nome = "Maria Cliente", Email = "cliente@raizes.com", SenhaHash = hashCliente, Perfil = PerfilUsuario.CLIENTE, ConsentimentoLgpd = true, DataConsentimento = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime(), CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() }
            );

            builder.Entity<Unidade>().HasData(
                new Unidade { Id = 1, Nome = "Matriz Recife-PE", Endereco = "Av. Boa Viagem, 1000", Cidade = "Recife", Estado = "PE", Ativa = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Unidade { Id = 2, Nome = "Filial Fortaleza-CE", Endereco = "Av. Beira Mar, 500", Cidade = "Fortaleza", Estado = "CE", Ativa = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Unidade { Id = 3, Nome = "Filial Salvador-BA", Endereco = "Rua do Carmo, 12", Cidade = "Salvador", Estado = "BA", Ativa = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() }
            );

            builder.Entity<Produto>().HasData(
                new Produto { Id = 1, Nome = "Acarajé", Descricao = "Acarajé baiano tradicional recheado com vatapá, caruru e camarão", Preco = 15.90m, Categoria = "Comida", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 2, Nome = "Tapioca de Carne Seca", Descricao = "Tapioca com manteiga de garrafa e carne seca acebolada com coalho", Preco = 12.50m, Categoria = "Comida", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 3, Nome = "Baião de Dois", Descricao = "Baião de dois tradicional com arroz, feijão de corda, queijo coalho e carne de sol", Preco = 22.00m, Categoria = "Comida", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 4, Nome = "Caldo de Sururu", Descricao = "Caldo afrodisíaco de sururu feito com leite de coco e azeite de dendê", Preco = 18.50m, Categoria = "Comida", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 5, Nome = "Cartola", Descricao = "Sobremesa de banana frita com queijo de coalho assado, açúcar e canela", Preco = 14.00m, Categoria = "Sobremesa", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 6, Nome = "Bolo de Rolo", Descricao = "Fatia fina de bolo de rolo pernambucano tradicional recheado com goiabada", Preco = 9.90m, Categoria = "Sobremesa", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 7, Nome = "Suco de Cajá", Descricao = "Suco natural de cajá gelado", Preco = 8.00m, Categoria = "Bebida", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() },
                new Produto { Id = 8, Nome = "Água de Coco", Descricao = "Copo de água de coco natural super gelado", Preco = 6.00m, Categoria = "Bebida", Ativo = true, CriadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() }
            );

            var estoques = new List<Estoque>();
            int estoqueId = 1;
            for (int unidadeId = 1; unidadeId <= 3; unidadeId++)
            {
                for (int produtoId = 1; produtoId <= 8; produtoId++)
                {
                    estoques.Add(new Estoque
                    {
                        Id = estoqueId++,
                        UnidadeId = unidadeId,
                        ProdutoId = produtoId,
                        Quantidade = 50,
                        AtualizadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime()
                    });
                }
            }
            builder.Entity<Estoque>().HasData(estoques);

            builder.Entity<Fidelidade>().HasData(
                new Fidelidade { Id = 1, UsuarioId = 5, PontosAcumulados = 0, PontosUtilizados = 0, SaldoPontos = 0, AtualizadoEm = DateTime.Parse("2026-06-22T22:00:00Z").ToUniversalTime() }
            );
        }
    }
}
