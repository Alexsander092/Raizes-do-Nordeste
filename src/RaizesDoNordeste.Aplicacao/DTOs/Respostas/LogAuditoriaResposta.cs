using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record LogAuditoriaResposta(
        int Id,
        int UsuarioId,
        string NomeUsuario,
        string Acao,
        string Entidade,
        int EntidadeId,
        string DetalhesJson,
        DateTime CriadoEm
    );
}
