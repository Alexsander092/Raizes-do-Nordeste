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
    public class ServicoFidelidade : IServicoFidelidade
    {
        private readonly IRepositorioFidelidade _repositorioFidelidade;
        private readonly IServicoAuditoria _servicoAuditoria;

        public ServicoFidelidade(
            IRepositorioFidelidade repositorioFidelidade,
            IServicoAuditoria servicoAuditoria)
        {
            _repositorioFidelidade = repositorioFidelidade;
            _servicoAuditoria = servicoAuditoria;
        }

        public async Task<FidelidadeResposta> ObterSaldoAsync(int usuarioId)
        {
            var fidelidade = await ObterOuCriarContaAsync(usuarioId);
            return new FidelidadeResposta(
                fidelidade.UsuarioId,
                fidelidade.PontosAcumulados,
                fidelidade.PontosUtilizados,
                fidelidade.SaldoPontos,
                fidelidade.AtualizadoEm
            );
        }

        public async Task<List<HistoricoFidelidadeResposta>> ObterHistoricoAsync(int usuarioId)
        {
            var fidelidade = await ObterOuCriarContaAsync(usuarioId);
            var historicos = await _repositorioFidelidade.ObterHistoricoPorFidelidadeIdAsync(fidelidade.Id);

            return historicos.Select(h => new HistoricoFidelidadeResposta(
                h.Id,
                h.Pontos,
                h.Tipo,
                h.Descricao,
                h.CriadoEm
            )).ToList();
        }

        public async Task<FidelidadeResposta> ResgatarPontosAsync(ResgatarPontosRequisicao requisicao, int usuarioId)
        {
            var fidelidade = await ObterOuCriarContaAsync(usuarioId);

            if (fidelidade.SaldoPontos < 100)
            {
                throw new InvalidOperationException("Resgate mínimo é de 100 pontos.");
            }

            if (fidelidade.SaldoPontos < requisicao.Pontos)
            {
                throw new InvalidOperationException($"Saldo de pontos insuficiente. Saldo disponível: {fidelidade.SaldoPontos}");
            }

            fidelidade.SaldoPontos -= requisicao.Pontos;
            fidelidade.PontosUtilizados += requisicao.Pontos;
            fidelidade.AtualizadoEm = DateTime.UtcNow;

            await _repositorioFidelidade.AtualizarAsync(fidelidade);

            var historico = new HistoricoFidelidade
            {
                FidelidadeId = fidelidade.Id,
                Pontos = -requisicao.Pontos,
                Tipo = "RESGATE",
                Descricao = $"Resgate de {requisicao.Pontos} pontos de fidelidade para desconto",
                CriadoEm = DateTime.UtcNow
            };

            await _repositorioFidelidade.AdicionarHistoricoAsync(historico);
            await _repositorioFidelidade.SalvarAlteracoesAsync();

            await _servicoAuditoria.RegistrarLogAsync(
                usuarioId,
                "FIDELIDADE_RESGATE",
                "Fidelidade",
                fidelidade.Id,
                new { PontosResgatados = requisicao.Pontos, NovoSaldo = fidelidade.SaldoPontos }
            );

            return new FidelidadeResposta(
                fidelidade.UsuarioId,
                fidelidade.PontosAcumulados,
                fidelidade.PontosUtilizados,
                fidelidade.SaldoPontos,
                fidelidade.AtualizadoEm
            );
        }

        private async Task<Fidelidade> ObterOuCriarContaAsync(int usuarioId)
        {
            var fidelidade = await _repositorioFidelidade.ObterPorUsuarioIdAsync(usuarioId);
            if (fidelidade == null)
            {
                fidelidade = new Fidelidade
                {
                    UsuarioId = usuarioId,
                    PontosAcumulados = 0,
                    PontosUtilizados = 0,
                    SaldoPontos = 0,
                    AtualizadoEm = DateTime.UtcNow
                };
                await _repositorioFidelidade.AdicionarAsync(fidelidade);
                await _repositorioFidelidade.SalvarAlteracoesAsync();
            }
            return fidelidade;
        }
    }
}
