using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Enums;
using RaizesDoNordeste.Dominio.Interfaces;

namespace RaizesDoNordeste.Aplicacao.Servicos
{
    public class ServicoEstoque : IServicoEstoque
    {
        private readonly IRepositorioEstoque _repositorioEstoque;
        private readonly IRepositorioProduto _repositorioProduto;
        private readonly IRepositorioUnidade _repositorioUnidade;
        private readonly IServicoAuditoria _servicoAuditoria;

        public ServicoEstoque(
            IRepositorioEstoque repositorioEstoque,
            IRepositorioProduto repositorioProduto,
            IRepositorioUnidade repositorioUnidade,
            IServicoAuditoria servicoAuditoria)
        {
            _repositorioEstoque = repositorioEstoque;
            _repositorioProduto = repositorioProduto;
            _repositorioUnidade = repositorioUnidade;
            _servicoAuditoria = servicoAuditoria;
        }

        public async Task<List<EstoqueResposta>> ConsultarPorUnidadeAsync(int unidadeId)
        {
            var estoques = await _repositorioEstoque.ObterPorUnidadeAsync(unidadeId);
            return estoques.Select(e => new EstoqueResposta(
                e.Id,
                e.UnidadeId,
                e.ProdutoId,
                e.Produto?.Nome ?? "Produto Desconhecido",
                e.Quantidade,
                e.AtualizadoEm
            )).ToList();
        }

        public async Task<EstoqueResposta> MovimentarAsync(MovimentarEstoqueRequisicao requisicao, int usuarioId)
        {
            var unidade = await _repositorioUnidade.ObterPorIdAsync(requisicao.UnidadeId);
            if (unidade == null)
            {
                throw new KeyNotFoundException("Unidade não encontrada.");
            }

            var produto = await _repositorioProduto.ObterPorIdAsync(requisicao.ProdutoId);
            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado.");
            }

            var estoque = await _repositorioEstoque.ObterPorUnidadeEProdutoAsync(requisicao.UnidadeId, requisicao.ProdutoId);

            if (estoque == null)
            {
                if (requisicao.Tipo == TipoMovimentacaoEstoque.SAIDA)
                {
                    throw new InvalidOperationException("Não há estoque cadastrado para realizar saída.");
                }

                estoque = new Estoque
                {
                    UnidadeId = requisicao.UnidadeId,
                    ProdutoId = requisicao.ProdutoId,
                    Quantidade = requisicao.Quantidade,
                    AtualizadoEm = DateTime.UtcNow
                };
                await _repositorioEstoque.AdicionarAsync(estoque);
            }
            else
            {
                if (requisicao.Tipo == TipoMovimentacaoEstoque.ENTRADA)
                {
                    estoque.Quantidade += requisicao.Quantidade;
                }
                else
                {
                    if (estoque.Quantidade < requisicao.Quantidade)
                    {
                        throw new InvalidOperationException($"Estoque insuficiente. Quantidade disponível: {estoque.Quantidade}");
                    }
                    estoque.Quantidade -= requisicao.Quantidade;
                }
                estoque.AtualizadoEm = DateTime.UtcNow;
                await _repositorioEstoque.AtualizarAsync(estoque);
            }

            await _repositorioEstoque.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                $"ESTOQUE_{requisicao.Tipo}",
                "Estoque",
                estoque.Id,
                new { UnidadeId = estoque.UnidadeId, ProdutoId = estoque.ProdutoId, QuantidadeMovimentada = requisicao.Quantidade, NovaQuantidade = estoque.Quantidade }
            );

            return new EstoqueResposta(
                estoque.Id,
                estoque.UnidadeId,
                estoque.ProdutoId,
                produto.Nome,
                estoque.Quantidade,
                estoque.AtualizadoEm
            );
        }
    }
}
