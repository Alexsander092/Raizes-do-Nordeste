using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record HistoricoFidelidadeResposta(
        int Id,
        int Pontos,
        string Tipo,
        string Descricao,
        DateTime CriadoEm
    );
}
