using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record FidelidadeResposta(
        int UsuarioId,
        int PontosAcumulados,
        int PontosUtilizados,
        int SaldoPontos,
        DateTime AtualizadoEm
    );
}
