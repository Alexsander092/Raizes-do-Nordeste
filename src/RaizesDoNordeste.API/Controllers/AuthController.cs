using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Route("auth")]
    public class AuthController : BaseController
    {
        private readonly IServicoAutenticacao _servicoAuth;

        public AuthController(IServicoAutenticacao servicoAuth)
        {
            _servicoAuth = servicoAuth;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenResposta>> Login([FromBody] LoginRequisicao requisicao)
        {
            var resposta = await _servicoAuth.LoginAsync(requisicao);
            return Ok(resposta);
        }

        [HttpPost("registrar")]
        [AllowAnonymous]
        public async Task<ActionResult<UsuarioResposta>> Registrar([FromBody] CriarUsuarioRequisicao requisicao)
        {
            var resposta = await _servicoAuth.RegistrarAsync(requisicao);
            return CreatedAtAction(nameof(Login), new { email = resposta.Email }, resposta);
        }
    }
}
