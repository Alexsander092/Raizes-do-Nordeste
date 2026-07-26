using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoEstoque
    {
        Task<List<EstoqueResposta>> ConsultarPorUnidadeAsync(int unidadeId);
        Task<EstoqueResposta> MovimentarAsync(MovimentarEstoqueRequisicao requisicao, int usuarioId);
    }
}
