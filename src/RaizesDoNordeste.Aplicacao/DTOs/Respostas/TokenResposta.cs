namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record TokenResposta(
        string AccessToken,
        string TokenType,
        int ExpiresIn,
        UsuarioResposta Usuario
    );
}
