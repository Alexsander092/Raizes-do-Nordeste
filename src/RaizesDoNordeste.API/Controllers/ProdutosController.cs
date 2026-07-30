using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize]
    [Route("produtos")]
    public class ProdutosController : BaseController
    {
        private readonly IServicoProduto _servicoProduto;

        public ProdutosController(IServicoProduto servicoProduto)
        {
            _servicoProduto = servicoProduto;
        }

        [HttpGet]
        public async Task<ActionResult<PaginacaoResposta<ProdutoResposta>>> ObterTodos(
            [FromQuery] string? categoria,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanhoPagina = 10)
        {
            var resposta = await _servicoProduto.ObterTodosPaginadoAsync(categoria, pagina, tamanhoPagina);
            return Ok(resposta);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoResposta>> ObterPorId(int id)
        {
            var resposta = await _servicoProduto.ObterPorIdAsync(id);
            return Ok(resposta);
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN,GERENTE")]
        public async Task<ActionResult<ProdutoResposta>> Criar([FromBody] CriarProdutoRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoProduto.CriarProdutoAsync(requisicao, usuarioId);
            return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN,GERENTE")]
        public async Task<ActionResult<ProdutoResposta>> Atualizar(int id, [FromBody] CriarProdutoRequisicao requisicao)
        {
            var usuarioId = ObterUsuarioIdLogado();
            var resposta = await _servicoProduto.AtualizarProdutoAsync(id, requisicao, usuarioId);
            return Ok(resposta);
        }
    }
}
