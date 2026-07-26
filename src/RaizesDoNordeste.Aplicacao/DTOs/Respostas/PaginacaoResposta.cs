using System;
using System.Collections.Generic;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record PaginacaoResposta<T>(
        List<T> Itens,
        int Pagina,
        int TamanhoPagina,
        int TotalItens,
        int TotalPaginas
    );
}
