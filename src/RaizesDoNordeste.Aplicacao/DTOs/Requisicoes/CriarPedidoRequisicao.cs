using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record CriarPedidoRequisicao(
        [Required(ErrorMessage = "O canal do pedido é obrigatório.")]
        [EnumDataType(typeof(CanalPedido), ErrorMessage = "Canal de pedido inválido.")]
        CanalPedido? CanalPedido,

        [Range(1, int.MaxValue, ErrorMessage = "O id da unidade deve ser maior que zero.")]
        int UnidadeId,

        [Required(ErrorMessage = "A lista de itens é obrigatória.")]
        [MinLength(1, ErrorMessage = "O pedido deve ter pelo menos 1 item.")]
        List<ItemPedidoRequisicao> Itens,

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Forma de pagamento inválida.")]
        FormaPagamento? FormaPagamento
    );
}
