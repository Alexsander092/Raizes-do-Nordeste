namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record CardapioItemResposta(
        int ProdutoId,
        string Nome,
        string Descricao,
        decimal Preco,
        string Categoria,
        bool Disponivel
    );
}
