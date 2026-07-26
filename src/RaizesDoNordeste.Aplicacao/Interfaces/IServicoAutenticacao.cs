using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoAutenticacao
    {
        Task<UsuarioResposta> RegistrarAsync(CriarUsuarioRequisicao requisicao);
        Task<TokenResposta> LoginAsync(LoginRequisicao requisicao);
    }
}
