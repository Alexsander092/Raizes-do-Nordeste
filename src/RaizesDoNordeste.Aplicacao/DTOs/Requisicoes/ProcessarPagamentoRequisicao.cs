using System.ComponentModel.DataAnnotations;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record ProcessarPagamentoRequisicao(
        [Range(1, int.MaxValue, ErrorMessage = "O id do pedido deve ser maior que zero.")]
        int PedidoId,

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Forma de pagamento inválida.")]
        FormaPagamento? FormaPagamento
    );
}
