using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record PagamentoResposta(
        int PagamentoId,
        int PedidoId,
        string Status,
        decimal Valor,
        string TransacaoExternaId,
        string Mensagem,
        DateTime CriadoEm
    );
}
