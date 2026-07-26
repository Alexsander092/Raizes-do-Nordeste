using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record ResgatarPontosRequisicao(
        [Required(ErrorMessage = "A quantidade de pontos é obrigatória.")]
        [Range(100, 100000, ErrorMessage = "O resgate mínimo é de 100 pontos.")]
        int Pontos
    );
}
