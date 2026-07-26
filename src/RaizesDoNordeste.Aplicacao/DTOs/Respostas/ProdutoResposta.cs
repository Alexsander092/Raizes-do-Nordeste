using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record ProdutoResposta(
        int Id,
        string Nome,
        string Descricao,
        decimal Preco,
        string Categoria,
        bool Ativo,
        DateTime CriadoEm
    );
}
