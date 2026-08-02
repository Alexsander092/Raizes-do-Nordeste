using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Dominio.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize]
    [Route("usuarios")]
    public class UsuariosController : BaseController
    {
        private readonly IRepositorioUsuario _repositorioUsuario;

        public UsuariosController(IRepositorioUsuario repositorioUsuario)
        {
            _repositorioUsuario = repositorioUsuario;
        }

        [HttpGet("perfil")]
        public async Task<ActionResult<UsuarioResposta>> ObterPerfil()
        {
            var usuarioId = ObterUsuarioIdLogado();
            var usuario = await _repositorioUsuario.ObterPorIdAsync(usuarioId);

            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuário não encontrado.");
            }

            return Ok(new UsuarioResposta(
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Perfil.ToString(),
                usuario.CriadoEm
            ));
        }
    }
}
