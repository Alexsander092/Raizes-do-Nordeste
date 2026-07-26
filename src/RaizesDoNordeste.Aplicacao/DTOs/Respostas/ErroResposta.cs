using System;
using System.Collections.Generic;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record ErroDetalheResposta(string Field, string Issue);

    public record ErroResposta(
        string Error,
        string Message,
        List<ErroDetalheResposta> Details,
        DateTime Timestamp,
        string Path,
        string RequestId
    );
}
