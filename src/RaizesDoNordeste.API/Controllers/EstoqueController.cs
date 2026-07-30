using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize(Roles = "ADMIN,GERENTE")]
    [Route("estoque")]
    public class EstoqueController : BaseController
    {
        private readonly IServicoEstoque _servicoEstoque;

        public EstoqueController(IServicoEstoque servicoEstoque)
        {
            _servicoEstoque = servicoEstoque;
        }

        [HttpGet]
        public async Task<ActionResult<List<EstoqueResposta>>> Consultar([FromQuery] int unidadeId)
        {
            var resposta = await _servicoEstoque.ConsultarPorUnidadeAsync(unidadeId);
            return Ok(resposta);
        }

        [HttpPost("movimentar")]
        public async Task<ActionResult<EstoqueResposta>> Movimentar([FromBody] MovimentarEstoqueRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoEstoque.MovimentarAsync(requisicao, usuarioId);
            return Ok(resposta);
        }
    }
}
