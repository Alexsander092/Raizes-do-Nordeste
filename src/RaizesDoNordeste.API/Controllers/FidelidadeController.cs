using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize(Roles = "CLIENTE")]
    [Route("fidelidade")]
    public class FidelidadeController : BaseController
    {
        private readonly IServicoFidelidade _servicoFidelidade;

        public FidelidadeController(IServicoFidelidade servicoFidelidade)
        {
            _servicoFidelidade = servicoFidelidade;
        }

        [HttpGet("saldo")]
        public async Task<ActionResult<FidelidadeResposta>> ObterSaldo()
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoFidelidade.ObterSaldoAsync(usuarioId);
            return Ok(resposta);
        }

        [HttpGet("historico")]
        public async Task<ActionResult<List<HistoricoFidelidadeResposta>>> ObterHistorico()
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoFidelidade.ObterHistoricoAsync(usuarioId);
            return Ok(resposta);
        }

        [HttpPost("resgatar")]
        public async Task<ActionResult<FidelidadeResposta>> Resgatar([FromBody] ResgatarPontosRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoFidelidade.ResgatarPontosAsync(requisicao, usuarioId);
            return Ok(resposta);
        }
    }
}
