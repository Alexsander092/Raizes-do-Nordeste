using System;
using System.Collections.Generic;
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
    public class ServicoPagamentoMock : IServicoPagamentoMock
    {
        private readonly IRepositorioPagamento _repositorioPagamento;
        private readonly IRepositorioPedido _repositorioPedido;
        private readonly IRepositorioEstoque _repositorioEstoque;
        private readonly IRepositorioFidelidade _repositorioFidelidade;
        private readonly IServicoAuditoria _servicoAuditoria;

        public ServicoPagamentoMock(
            IRepositorioPagamento repositorioPagamento,
            IRepositorioPedido repositorioPedido,
            IRepositorioEstoque repositorioEstoque,
            IRepositorioFidelidade repositorioFidelidade,
            IServicoAuditoria servicoAuditoria)
        {
            _repositorioPagamento = repositorioPagamento;
            _repositorioPedido = repositorioPedido;
            _repositorioEstoque = repositorioEstoque;
            _repositorioFidelidade = repositorioFidelidade;
            _servicoAuditoria = servicoAuditoria;
        }

        public async Task<PagamentoResposta> ProcessarPagamentoAsync(
            ProcessarPagamentoRequisicao requisicao,
            int usuarioId,
            string perfilUsuario)
        {
            var pedido = await _repositorioPedido.ObterPorIdComItensAsync(requisicao.PedidoId);
            if (pedido == null)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Pedido não encontrado.");
            }

            if (perfilUsuario == "CLIENTE" && pedido.UsuarioId != usuarioId)
            {
                throw new RegraNegocioException(
                    403,
                    "ACESSO_NEGADO",
                    "Você não tem permissão para processar o pagamento deste pedido.");
            }

            if (pedido.Status != StatusPedido.AGUARDANDO_PAGAMENTO)
            {
                throw new RegraNegocioException(409, "PEDIDO_JA_PROCESSADO", "Este pedido já possui um pagamento aprovado ou foi cancelado.");
            }

            var totalArredondado = (int)Math.Round(pedido.Total);
            var statusPagamento = (totalArredondado % 7 == 0) ? StatusPagamento.RECUSADO : StatusPagamento.APROVADO;

            var transacaoExternaId = Guid.NewGuid().ToString();
            var mensagem = statusPagamento == StatusPagamento.APROVADO 
                ? "Pagamento aprovado com sucesso." 
                : "Pagamento recusado pelo gateway.";

            var pagamento = new Pagamento
            {
                PedidoId = pedido.Id,
                Status = statusPagamento,
                Valor = pedido.Total,
                TransacaoExternaId = transacaoExternaId,
                Mensagem = mensagem,
                CriadoEm = DateTime.UtcNow
            };

            await _repositorioPagamento.AdicionarAsync(pagamento);
            await _repositorioPagamento.SalvarAlteracoesAsync();

            if (statusPagamento == StatusPagamento.APROVADO)
            {
                pedido.Status = StatusPedido.PAGO;
                pedido.AtualizadoEm = DateTime.UtcNow;
                await _repositorioPedido.AtualizarAsync(pedido);

                foreach (var item in pedido.Itens)
                {
                    var estoque = await _repositorioEstoque.ObterPorUnidadeEProdutoAsync(pedido.UnidadeId, item.ProdutoId);
                    if (estoque != null)
                    {
                        estoque.Quantidade = Math.Max(0, estoque.Quantidade - item.Quantidade);
                        estoque.AtualizadoEm = DateTime.UtcNow;
                        await _repositorioEstoque.AtualizarAsync(estoque);
                    }
                }
                await _repositorioEstoque.SalvarAlteracoesAsync();

                var pontos = (int)Math.Floor(pedido.Total);
                if (pontos > 0)
                {
                    var fidelidade = await _repositorioFidelidade.ObterPorUsuarioIdAsync(pedido.UsuarioId);
                    if (fidelidade == null)
                    {
                        fidelidade = new Fidelidade
                        {
                            UsuarioId = pedido.UsuarioId,
                            PontosAcumulados = pontos,
                            PontosUtilizados = 0,
                            SaldoPontos = pontos,
                            AtualizadoEm = DateTime.UtcNow
                        };
                        await _repositorioFidelidade.AdicionarAsync(fidelidade);
                    }
                    else
                    {
                        fidelidade.PontosAcumulados += pontos;
                        fidelidade.SaldoPontos += pontos;
                        fidelidade.AtualizadoEm = DateTime.UtcNow;
                        await _repositorioFidelidade.AtualizarAsync(fidelidade);
                    }

                    var historico = new HistoricoFidelidade
                    {
                        FidelidadeId = fidelidade.Id,
                        Pontos = pontos,
                        Tipo = "ACUMULO",
                        Descricao = $"Pontos acumulados ref. ao pedido #{pedido.Id}",
                        CriadoEm = DateTime.UtcNow
                    };
                    await _repositorioFidelidade.AdicionarHistoricoAsync(historico);
                    await _repositorioFidelidade.SalvarAlteracoesAsync();
                }

                await _servicoAuditoria.RegistrarLogAsync(
                    usuarioId,
                    "PAGAMENTO_APROVADO",
                    "Pedido",
                    pedido.Id,
                    new { Valor = pedido.Total, TransacaoId = transacaoExternaId }
                );
            }
            else
            {
                await _servicoAuditoria.RegistrarLogAsync(
                    usuarioId,
                    "PAGAMENTO_RECUSADO",
                    "Pedido",
                    pedido.Id,
                    new { Valor = pedido.Total, TransacaoId = transacaoExternaId }
                );
            }

            await _repositorioPedido.SalvarAlteracoesAsync();

            return new PagamentoResposta(
                pagamento.Id,
                pagamento.PedidoId,
                pagamento.Status.ToString(),
                pagamento.Valor,
                pagamento.TransacaoExternaId,
                pagamento.Mensagem,
                pagamento.CriadoEm
            );
        }

        public async Task<PagamentoResposta> ObterPagamentoPorPedidoIdAsync(int pedidoId, int usuarioId, string perfilUsuario)
        {
            var pagamento = await _repositorioPagamento.ObterPorPedidoIdAsync(pedidoId);
            if (pagamento == null)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Pagamento não encontrado para este pedido.");
            }

            var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId);
            if (pedido == null)
            {
                throw new RegraNegocioException(404, "NAO_ENCONTRADO", "Pedido não encontrado.");
            }

            if (perfilUsuario == "CLIENTE" && pedido.UsuarioId != usuarioId)
            {
                throw new RegraNegocioException(403, "ACESSO_NEGADO", "Você não tem permissão para acessar este pagamento.");
            }

            return new PagamentoResposta(
                pagamento.Id,
                pagamento.PedidoId,
                pagamento.Status.ToString(),
                pagamento.Valor,
                pagamento.TransacaoExternaId,
                pagamento.Mensagem,
                pagamento.CriadoEm
            );
        }
    }
}
