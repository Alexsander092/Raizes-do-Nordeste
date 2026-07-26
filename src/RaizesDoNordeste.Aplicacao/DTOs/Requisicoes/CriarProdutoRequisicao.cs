using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record CriarProdutoRequisicao(
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        string Nome,

        [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
        string Descricao,

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, 10000.00, ErrorMessage = "O preço deve ser maior que zero.")]
        decimal Preco,

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        [StringLength(100, ErrorMessage = "A categoria pode ter no máximo 100 caracteres.")]
        string Categoria
    );
}
