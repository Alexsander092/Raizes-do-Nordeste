using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace RaizesDoNordeste.API.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected int ObterUsuarioIdLogado()
        {
            var claimId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claimId, out var id) ? id : 0;
        }

        protected string ObterPerfilUsuarioLogado()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }
    }
}
