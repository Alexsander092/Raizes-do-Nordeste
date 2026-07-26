using System.Threading.Tasks;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.Aplicacao.Interfaces
{
    public interface IServicoProduto
    {
        Task<ProdutoResposta> ObterPorIdAsync(int id);
        Task<PaginacaoResposta<ProdutoResposta>> ObterTodosPaginadoAsync(string? categoria, int pagina, int tamanhoPagina);
        Task<ProdutoResposta> CriarProdutoAsync(CriarProdutoRequisicao requisicao, int usuarioId);
        Task<ProdutoResposta> AtualizarProdutoAsync(int id, CriarProdutoRequisicao requisicao, int usuarioId);
    }
}
