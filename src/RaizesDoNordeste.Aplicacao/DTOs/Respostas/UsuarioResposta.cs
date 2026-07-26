using System;

namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record UsuarioResposta(
        int Id,
        string Nome,
        string Email,
        string Perfil,
        DateTime CriadoEm
    );
}
