using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record EstoqueResposta(
        int Id,
        int UnidadeId,
        int ProdutoId,
        string NomeProduto,
        int Quantidade,
        DateTime AtualizadoEm
    );
}
