using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record ItemPedidoRequisicao(
        [Required(ErrorMessage = "O id do produto é obrigatório.")]
        int ProdutoId,

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, 100, ErrorMessage = "A quantidade deve ser entre 1 e 100.")]
        int Quantidade
    );
}
