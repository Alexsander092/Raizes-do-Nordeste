using System;
using System.Collections.Generic;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record PedidoResposta(
        int PedidoId,
        string CanalPedido,
        string Status,
        decimal Total,
        List<ItemPedidoResposta> Itens,
        DateTime CriadoEm
    );
}
