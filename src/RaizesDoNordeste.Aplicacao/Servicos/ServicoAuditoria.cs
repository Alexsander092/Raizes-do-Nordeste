using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Interfaces;

namespace RaizesDoNordeste.Aplicacao.Servicos
{
    public class ServicoAuditoria : IServicoAuditoria
    {
        private readonly IRepositorioLogAuditoria _repositorio;

        public ServicoAuditoria(IRepositorioLogAuditoria repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task RegistrarLogAsync(int usuarioId, string acao, string entidade, int entidadeId, object detalhes)
        {
            var detalhesJson = string.Empty;
            if (detalhes != null)
            {
                detalhesJson = JsonSerializer.Serialize(detalhes);
            }

            var log = new LogAuditoria
            {
                UsuarioId = usuarioId,
                Acao = acao,
                Entidade = entidade,
                EntidadeId = entidadeId,
                DetalhesJson = detalhesJson,
                CriadoEm = DateTime.UtcNow
            };

            await _repositorio.AdicionarAsync(log);
            await _repositorio.SalvarAlteracoesAsync();
        }

        public async Task<List<LogAuditoriaResposta>> ObterTodosLogsAsync()
        {
            var logs = await _repositorio.ObterTodosAsync();
            return logs.Select(l => new LogAuditoriaResposta(
                l.Id,
                l.UsuarioId,
                l.Usuario?.Nome ?? "Usuário Desconhecido",
                l.Acao,
                l.Entidade,
                l.EntidadeId,
                l.DetalhesJson,
                l.CriadoEm
            )).ToList();
        }
    }
}
