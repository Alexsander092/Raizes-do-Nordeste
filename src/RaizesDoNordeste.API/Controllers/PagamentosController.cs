using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize]
    [Route("pagamentos")]
    public class PagamentosController : BaseController
    {
        private readonly IServicoPagamentoMock _servicoPagamento;

        public PagamentosController(IServicoPagamentoMock servicoPagamento)
        {
            _servicoPagamento = servicoPagamento;
        }

        [HttpPost]
        [Authorize(Roles = "CLIENTE,ATENDENTE")]
        public async Task<ActionResult<PagamentoResposta>> Processar([FromBody] ProcessarPagamentoRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var perfil = ObterPerfilUsuarioLogado();
            var resposta = await _servicoPagamento.ProcessarPagamentoAsync(requisicao, usuarioId, perfil);
            return Ok(resposta);
        }

        [HttpGet("{pedidoId}")]
        public async Task<ActionResult<PagamentoResposta>> ObterPorPedidoId(int pedidoId)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var perfil = ObterPerfilUsuarioLogado();
            var resposta = await _servicoPagamento.ObterPagamentoPorPedidoIdAsync(pedidoId, usuarioId, perfil);
            return Ok(resposta);
        }
    }
}
