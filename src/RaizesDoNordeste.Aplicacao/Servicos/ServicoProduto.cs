using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;

namespace RaizesDoNordeste.Aplicacao.Servicos
{
    public class ServicoProduto : IServicoProduto
    {
        private readonly IRepositorioProduto _repositorioProduto;
        private readonly IServicoAuditoria _servicoAuditoria;

        public ServicoProduto(IRepositorioProduto repositorioProduto, IServicoAuditoria servicoAuditoria)
        {
            _repositorioProduto = repositorioProduto;
            _servicoAuditoria = servicoAuditoria;
        }

        public async Task<ProdutoResposta> ObterPorIdAsync(int id)
        {
            var produto = await _repositorioProduto.ObterPorIdAsync(id);
            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado.");
            }

            return new ProdutoResposta(
                produto.Id,
                produto.Nome,
                produto.Descricao,
                produto.Preco,
                produto.Categoria,
                produto.Ativo,
                produto.CriadoEm
            );
        }

        public async Task<PaginacaoResposta<ProdutoResposta>> ObterTodosPaginadoAsync(string? categoria, int pagina, int tamanhoPagina)
        {
            var totalItens = await _repositorioProduto.ObterTotalItensAsync(categoria);
            var totalPaginas = (int)Math.Ceiling((double)totalItens / tamanhoPagina);

            var produtos = await _repositorioProduto.ObterTodosPaginadoAsync(categoria, pagina, tamanhoPagina);

            var itensDto = produtos.Select(p => new ProdutoResposta(
                p.Id,
                p.Nome,
                p.Descricao,
                p.Preco,
                p.Categoria,
                p.Ativo,
                p.CriadoEm
            )).ToList();

            return new PaginacaoResposta<ProdutoResposta>(
                itensDto,
                pagina,
                tamanhoPagina,
                totalItens,
                totalPaginas
            );
        }

        public async Task<ProdutoResposta> CriarProdutoAsync(CriarProdutoRequisicao requisicao, int usuarioId)
        {
            var produto = new Produto
            {
                Nome = requisicao.Nome,
                Descricao = requisicao.Descricao,
                Preco = requisicao.Preco,
                Categoria = requisicao.Categoria,
                Ativo = true,
                CriadoEm = DateTime.UtcNow
            };

            await _repositorioProduto.AdicionarAsync(produto);
            await _repositorioProduto.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "PRODUTO_CRIADO",
                "Produto",
                produto.Id,
                new { Nome = produto.Nome, Preco = produto.Preco }
            );

            return new ProdutoResposta(
                produto.Id,
                produto.Nome,
                produto.Descricao,
                produto.Preco,
                produto.Categoria,
                produto.Ativo,
                produto.CriadoEm
            );
        }

        public async Task<ProdutoResposta> AtualizarProdutoAsync(int id, CriarProdutoRequisicao requisicao, int usuarioId)
        {
            var produto = await _repositorioProduto.ObterPorIdAsync(id);
            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado.");
            }

            var precoAnterior = produto.Preco;
            var nomeAnterior = produto.Nome;

            produto.Nome = requisicao.Nome;
            produto.Descricao = requisicao.Descricao;
            produto.Preco = requisicao.Preco;
            produto.Categoria = requisicao.Categoria;

            await _repositorioProduto.AtualizarAsync(produto);
            await _repositorioProduto.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "PRODUTO_ATUALIZADO",
                "Produto",
                produto.Id,
                new { NomeAnterior = nomeAnterior, NovoNome = produto.Nome, PrecoAnterior = precoAnterior, NovoPreco = produto.Preco }
            );

            return new ProdutoResposta(
                produto.Id,
                produto.Nome,
                produto.Descricao,
                produto.Preco,
                produto.Categoria,
                produto.Ativo,
                produto.CriadoEm
            );
        }
    }
}
