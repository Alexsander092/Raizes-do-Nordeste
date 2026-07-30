using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize]
    [Route("pedidos")]
    public class PedidosController : BaseController
    {
        private readonly IServicoPedido _servicoPedido;

        public PedidosController(IServicoPedido servicoPedido)
        {
            _servicoPedido = servicoPedido;
        }

        [HttpPost]
        [Authorize(Roles = "CLIENTE,ATENDENTE")]
        public async Task<ActionResult<PedidoResposta>> Criar([FromBody] CriarPedidoRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoPedido.CriarPedidoAsync(requisicao, usuarioId);
            return CreatedAtAction(nameof(ObterPorId), new { id = resposta.PedidoId }, resposta);
        }

        [HttpGet]
        public async Task<ActionResult<PaginacaoResposta<PedidoResposta>>> ObterTodos(
            [FromQuery] CanalPedido? canalPedido,
            [FromQuery] StatusPedido? status,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanhoPagina = 10)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var perfil = ObterPerfilUsuarioLogado();

            int? filtroUsuarioId = null;
            if (perfil == "CLIENTE")
            {
                filtroUsuarioId = usuarioId;
            }

            var resposta = await _servicoPedido.ObterPedidosPaginadoAsync(filtroUsuarioId, canalPedido, status, pagina, tamanhoPagina);
            return Ok(resposta);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoResposta>> ObterPorId(int id)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var perfil = ObterPerfilUsuarioLogado();
            var resposta = await _servicoPedido.ObterPorIdAsync(id, usuarioId, perfil);
            return Ok(resposta);
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "GERENTE,COZINHA,ATENDENTE")]
        public async Task<ActionResult<PedidoResposta>> AtualizarStatus(int id, [FromBody] StatusPedidoUpdate requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoPedido.AtualizarStatusAsync(id, requisicao.NovoStatus, usuarioId);
            return Ok(resposta);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "CLIENTE,GERENTE")]
        public async Task<ActionResult<PedidoResposta>> Cancelar(int id)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var perfil = ObterPerfilUsuarioLogado();
            var resposta = await _servicoPedido.CancelarPedidoAsync(id, usuarioId, perfil);
            return Ok(resposta);
        }
    }

    public class StatusPedidoUpdate
    {
        public StatusPedido NovoStatus { get; set; }
    }
}
