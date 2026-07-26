using System.Collections.Generic;
using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoUnidade
    {
        Task<UnidadeResposta> ObterPorIdAsync(int id);
        Task<List<UnidadeResposta>> ObterTodasAtivasAsync();
        Task<List<CardapioItemResposta>> ObterCardapioAsync(int unidadeId);
        Task<UnidadeResposta> CriarUnidadeAsync(CriarUnidadeRequisicao requisicao, int usuarioId);
    }
}
