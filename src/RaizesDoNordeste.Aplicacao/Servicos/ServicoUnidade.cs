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
    public class ServicoUnidade : IServicoUnidade
    {
        private readonly IRepositorioUnidade _repositorioUnidade;
        private readonly IRepositorioEstoque _repositorioEstoque;
        private readonly IServicoAuditoria _servicoAuditoria;

        public ServicoUnidade(
            IRepositorioUnidade repositorioUnidade,
            IRepositorioEstoque repositorioEstoque,
            IServicoAuditoria servicoAuditoria)
        {
            _repositorioUnidade = repositorioUnidade;
            _repositorioEstoque = repositorioEstoque;
            _servicoAuditoria = servicoAuditoria;
        }

        public async Task<UnidadeResposta> ObterPorIdAsync(int id)
        {
            var unidade = await _repositorioUnidade.ObterPorIdAsync(id);
            if (unidade == null)
            {
                throw new KeyNotFoundException("Unidade não encontrada.");
            }

            return new UnidadeResposta(
                unidade.Id,
                unidade.Nome,
                unidade.Endereco,
                unidade.Cidade,
                unidade.Estado,
                unidade.Ativa
            );
        }

        public async Task<List<UnidadeResposta>> ObterTodasAtivasAsync()
        {
            var unidades = await _repositorioUnidade.ObterTodasAtivasAsync();
            return unidades.Select(u => new UnidadeResposta(
                u.Id,
                u.Nome,
                u.Endereco,
                u.Cidade,
                u.Estado,
                u.Ativa
            )).ToList();
        }

        public async Task<List<CardapioItemResposta>> ObterCardapioAsync(int unidadeId)
        {
            var unidade = await _repositorioUnidade.ObterPorIdAsync(unidadeId);
            if (unidade == null || !unidade.Ativa)
            {
                throw new KeyNotFoundException("Unidade não encontrada ou inativa.");
            }

            var estoques = await _repositorioEstoque.ObterPorUnidadeAsync(unidadeId);

            return estoques
                .Where(estoque => estoque.Produto != null && estoque.Produto.Ativo)
                .OrderBy(estoque => estoque.Produto!.Categoria)
                .ThenBy(estoque => estoque.Produto!.Nome)
                .Select(estoque => new CardapioItemResposta(
                    estoque.ProdutoId,
                    estoque.Produto!.Nome,
                    estoque.Produto.Descricao,
                    estoque.Produto.Preco,
                    estoque.Produto.Categoria,
                    estoque.Quantidade > 0
                ))
                .ToList();
        }

        public async Task<UnidadeResposta> CriarUnidadeAsync(CriarUnidadeRequisicao requisicao, int usuarioId)
        {
            var unidade = new Unidade
            {
                Nome = requisicao.Nome,
                Endereco = requisicao.Endereco,
                Cidade = requisicao.Cidade,
                Estado = requisicao.Estado,
                Ativa = true,
                CriadoEm = DateTime.UtcNow
            };

            await _repositorioUnidade.AdicionarAsync(unidade);
            await _repositorioUnidade.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "UNIDADE_CRIADA",
                "Unidade",
                unidade.Id,
                new { Nome = unidade.Nome, Cidade = unidade.Cidade }
            );

            return new UnidadeResposta(
                unidade.Id,
                unidade.Nome,
                unidade.Endereco,
                unidade.Cidade,
                unidade.Estado,
                unidade.Ativa
            );
        }
    }
}
