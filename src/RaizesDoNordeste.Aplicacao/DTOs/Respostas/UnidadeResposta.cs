namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record UnidadeResposta(
        int Id,
        string Nome,
        string Endereco,
        string Cidade,
        string Estado,
        bool Ativa
    );
}
