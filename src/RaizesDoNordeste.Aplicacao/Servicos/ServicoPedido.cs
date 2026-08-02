using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Enums;
using RaizesDoNordeste.Dominio.Excecoes;
using RaizesDoNordeste.Dominio.Interfaces;

namespace RaizesDoNordeste.Aplicacao.Servicos
{
    public class ServicoPedido : IServicoPedido
    {
        private readonly IRepositorioPedido _repositorioPedido;
        private readonly IRepositorioProduto _repositorioProduto;
        private readonly IRepositorioUnidade _repositorioUnidade;
        private readonly IRepositorioEstoque _repositorioEstoque;
        private readonly IServicoAuditoria _servicoAuditoria;

        public ServicoPedido(
            IRepositorioPedido repositorioPedido,
            IRepositorioProduto repositorioProduto,
            IRepositorioUnidade repositorioUnidade,
            IRepositorioEstoque repositorioEstoque,
            IServicoAuditoria servicoAuditoria)
        {
            _repositorioPedido = repositorioPedido;
            _repositorioProduto = repositorioProduto;
            _repositorioUnidade = repositorioUnidade;
            _repositorioEstoque = repositorioEstoque;
            _servicoAuditoria = servicoAuditoria;
        }

        public async Task<PedidoResposta> CriarPedidoAsync(CriarPedidoRequisicao requisicao, int usuarioId)
        {
            var unidade = await _repositorioUnidade.ObterPorIdAsync(requisicao.UnidadeId);
            if (unidade == null || !unidade.Ativa)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Unidade não encontrada ou inativa.");
            }

            var itensPedido = new List<ItemPedido>();
            var errosEstoque = new List<(string Campo, string Mensagem)>();
            decimal total = 0;

            for (int i = 0; i < requisicao.Itens.Count; i++)
            {
                var itemReq = requisicao.Itens[i];
                var produto = await _repositorioProduto.ObterPorIdAsync(itemReq.ProdutoId);
                if (produto == null || !produto.Ativo)
                {
                    throw new RegraNegocioException(404, "NAO_ENCONTRADO", $"Produto com ID {itemReq.ProdutoId} não encontrado ou inativo.");
                }

                var estoque = await _repositorioEstoque.ObterPorUnidadeEProdutoAsync(requisicao.UnidadeId, itemReq.ProdutoId);
                var disponivel = estoque?.Quantidade ?? 0;

                if (disponivel < itemReq.Quantidade)
                {
                    errosEstoque.Add(($"itens[{i}].quantidade", $"Solicitado: {itemReq.Quantidade}. Disponível: {disponivel}"));
                }

                var subtotal = produto.Preco * itemReq.Quantidade;
                total += subtotal;

                itensPedido.Add(new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = itemReq.Quantidade,
                    PrecoUnitario = produto.Preco,
                    Subtotal = subtotal
                });
            }

            if (errosEstoque.Any())
            {
                throw new RegraNegocioException(409, "ESTOQUE_INSUFICIENTE", "Não há quantidade suficiente para um ou mais itens.", errosEstoque);
            }

            var pedido = new Pedido
            {
                UsuarioId = usuarioId,
                UnidadeId = requisicao.UnidadeId,
                CanalPedido = requisicao.CanalPedido!.Value,
                Status = StatusPedido.AGUARDANDO_PAGAMENTO,
                FormaPagamento = requisicao.FormaPagamento!.Value,
                Total = total,
                CriadoEm = DateTime.UtcNow,
                Itens = itensPedido
            };

            await _repositorioPedido.AdicionarAsync(pedido);
            await _repositorioPedido.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "PEDIDO_CRIADO",
                "Pedido",
                pedido.Id,
                new { UnidadeId = pedido.UnidadeId, Total = pedido.Total, Canal = pedido.CanalPedido.ToString() }
            );

            return await MapearParaRespostaAsync(pedido);
        }

        public async Task<PaginacaoResposta<PedidoResposta>> ObterPedidosPaginadoAsync(int? usuarioId, CanalPedido? canal, StatusPedido? status, int pagina, int tamanhoPagina)
        {
            var totalItens = await _repositorioPedido.ObterTotalItensAsync(usuarioId, canal, status);
            var totalPaginas = (int)Math.Ceiling((double)totalItens / tamanhoPagina);

            var pedidos = await _repositorioPedido.ObterTodosPaginadoAsync(usuarioId, canal, status, pagina, tamanhoPagina);

            var itensDto = new List<PedidoResposta>();
            foreach (var p in pedidos)
            {
                var pComItens = await _repositorioPedido.ObterPorIdComItensAsync(p.Id);
                if (pComItens != null)
                {
                    itensDto.Add(await MapearParaRespostaAsync(pComItens));
                }
            }

            return new PaginacaoResposta<PedidoResposta>(
                itensDto,
                pagina,
                tamanhoPagina,
                totalItens,
                totalPaginas
            );
        }

        public async Task<PedidoResposta> ObterPorIdAsync(int id, int usuarioId, string perfilUsuario)
        {
            var pedido = await _repositorioPedido.ObterPorIdComItensAsync(id);
            if (pedido == null)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Pedido não encontrado.");
            }

            if (perfilUsuario == "CLIENTE" && pedido.UsuarioId != usuarioId)
            {
                throw new RegraNegocioException(403, "ACESSO_NEGADO", "Você não tem permissão para acessar este pedido.");
            }

            return await MapearParaRespostaAsync(pedido);
        }

        public async Task<PedidoResposta> AtualizarStatusAsync(int id, StatusPedido novoStatus, int usuarioId)
        {
            var pedido = await _repositorioPedido.ObterPorIdComItensAsync(id);
            if (pedido == null)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Pedido não encontrado.");
            }

            var statusAnterior = pedido.Status;

            if (!TransicaoDeStatusPermitida(statusAnterior, novoStatus))
            {
                throw new RegraNegocioException(
                    409,
                    "TRANSICAO_STATUS_INVALIDA",
                    $"Não é permitido alterar o pedido de {statusAnterior} para {novoStatus}.");
            }

            pedido.Status = novoStatus;
            pedido.AtualizadoEm = DateTime.UtcNow;

            await _repositorioPedido.AtualizarAsync(pedido);
            await _repositorioPedido.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "STATUS_PEDIDO_ALTERADO",
                "Pedido",
                pedido.Id,
                new { StatusAnterior = statusAnterior.ToString(), StatusNovo = novoStatus.ToString() }
            );

            return await MapearParaRespostaAsync(pedido);
        }

        public async Task<PedidoResposta> CancelarPedidoAsync(int id, int usuarioId, string perfilUsuario)
        {
            var pedido = await _repositorioPedido.ObterPorIdComItensAsync(id);
            if (pedido == null)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Pedido não encontrado.");
            }

            if (perfilUsuario == "CLIENTE" && pedido.UsuarioId != usuarioId)
            {
                throw new RegraNegocioException(403, "ACESSO_NEGADO", "Você não tem permissão para cancelar este pedido.");
            }

            if (pedido.Status == StatusPedido.CANCELADO)
            {
                return await MapearParaRespostaAsync(pedido);
            }

            if (pedido.Status != StatusPedido.AGUARDANDO_PAGAMENTO)
            {
                throw new RegraNegocioException(
                    409,
                    "CANCELAMENTO_NAO_PERMITIDO",
                    "O pedido só pode ser cancelado antes da aprovação do pagamento.");
            }

            var statusAnterior = pedido.Status;
            pedido.Status = StatusPedido.CANCELADO;
            pedido.AtualizadoEm = DateTime.UtcNow;

            await _repositorioPedido.AtualizarAsync(pedido);
            await _repositorioPedido.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "PEDIDO_CANCELADO",
                "Pedido",
                pedido.Id,
                new { StatusAnterior = statusAnterior.ToString() }
            );

            return await MapearParaRespostaAsync(pedido);
        }

        private static bool TransicaoDeStatusPermitida(StatusPedido statusAtual, StatusPedido novoStatus)
        {
            return (statusAtual, novoStatus) switch
            {
                (StatusPedido.PAGO, StatusPedido.EM_PREPARO) => true,
                (StatusPedido.EM_PREPARO, StatusPedido.PRONTO) => true,
                (StatusPedido.PRONTO, StatusPedido.ENTREGUE) => true,
                _ => false
            };
        }

        private Task<PedidoResposta> MapearParaRespostaAsync(Pedido pedido)
        {
            var itensDto = pedido.Itens.Select(i => new ItemPedidoResposta(
                i.ProdutoId,
                i.Produto?.Nome ?? "Produto Desconhecido",
                i.Quantidade,
                i.PrecoUnitario,
                i.Subtotal
            )).ToList();

            return Task.FromResult(new PedidoResposta(
                pedido.Id,
                pedido.CanalPedido.ToString(),
                pedido.Status.ToString(),
                pedido.Total,
                itensDto,
                pedido.CriadoEm
            ));
        }
    }
}
