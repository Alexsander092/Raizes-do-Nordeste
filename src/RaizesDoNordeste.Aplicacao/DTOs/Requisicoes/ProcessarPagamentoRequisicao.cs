using System.ComponentModel.DataAnnotations;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record ProcessarPagamentoRequisicao(
        [Required(ErrorMessage = "O id do pedido é obrigatório.")]
        int PedidoId,

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Forma de pagamento inválida.")]
        FormaPagamento FormaPagamento
    );
}
