using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;

namespace RaizesDoNordeste.API.Controllers
{
    [Authorize(Roles = "ADMIN,GERENTE")]
    [Route("auditoria")]
    public class AuditoriaController : BaseController
    {
        private readonly IServicoAuditoria _servicoAuditoria;

        public AuditoriaController(IServicoAuditoria servicoAuditoria)
        {
            _servicoAuditoria = servicoAuditoria;
        }

        [HttpGet]
        public async Task<ActionResult<List<LogAuditoriaResposta>>> ObterTodos()
        {
            var resposta = await _servicoAuditoria.ObterTodosLogsAsync();
            return Ok(resposta);
        }
    }
}
