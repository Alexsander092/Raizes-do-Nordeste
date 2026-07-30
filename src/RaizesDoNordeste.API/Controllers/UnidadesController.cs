using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize]
    [Route("unidades")]
    public class UnidadesController : BaseController
    {
        private readonly IServicoUnidade _servicoUnidade;

        public UnidadesController(IServicoUnidade servicoUnidade)
        {
            _servicoUnidade = servicoUnidade;
        }

        [HttpGet]
        public async Task<ActionResult<List<UnidadeResposta>>> ObterTodas()
        {
            var resposta = await _servicoUnidade.ObterTodasAtivasAsync();
            return Ok(resposta);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UnidadeResposta>> ObterPorId(int id)
        {
            var resposta = await _servicoUnidade.ObterPorIdAsync(id);
            return Ok(resposta);
        }

        [HttpGet("{id}/cardapio")]
        [AllowAnonymous]
        public async Task<ActionResult<List<CardapioItemResposta>>> ObterCardapio(int id)
        {
            var resposta = await _servicoUnidade.ObterCardapioAsync(id);
            return Ok(resposta);
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<UnidadeResposta>> Criar([FromBody] CriarUnidadeRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoUnidade.CriarUnidadeAsync(requisicao, usuarioId);
            return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
        }
    }
}
