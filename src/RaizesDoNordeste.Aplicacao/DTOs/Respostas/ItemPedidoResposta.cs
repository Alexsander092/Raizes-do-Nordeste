namespace RaizesDoNordeste.Aplicacao.DTOs.Respostas
{
    public record ItemPedidoResposta(
        int ProdutoId,
        string NomeProduto,
        int Quantidade,
        decimal PrecoUnitario,
        decimal Subtotal
    );
}
