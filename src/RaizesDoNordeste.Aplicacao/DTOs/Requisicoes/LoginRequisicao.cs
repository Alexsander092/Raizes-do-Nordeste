using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record LoginRequisicao(
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        string Email,

        [Required(ErrorMessage = "A senha é obrigatória.")]
        string Senha
    );
}
