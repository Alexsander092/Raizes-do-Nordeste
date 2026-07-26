using System.ComponentModel.DataAnnotations;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record MovimentarEstoqueRequisicao(
        [Required(ErrorMessage = "O id da unidade é obrigatório.")]
        int UnidadeId,

        [Required(ErrorMessage = "O id do produto é obrigatório.")]
        int ProdutoId,

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, 100000, ErrorMessage = "A quantidade movimentada deve ser de pelo menos 1.")]
        int Quantidade,

        [Required(ErrorMessage = "O tipo de movimentação é obrigatório.")]
        [EnumDataType(typeof(TipoMovimentacaoEstoque), ErrorMessage = "Tipo de movimentação inválido.")]
        TipoMovimentacaoEstoque Tipo
    );
}
