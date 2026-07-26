using System.ComponentModel.DataAnnotations;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record CriarUnidadeRequisicao(
        [Required(ErrorMessage = "O nome da unidade é obrigatório.")]
        [StringLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
        string Nome,

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [StringLength(250, ErrorMessage = "O endereço pode ter no máximo 250 caracteres.")]
        string Endereco,

        [Required(ErrorMessage = "A cidade é obrigatória.")]
        [StringLength(100, ErrorMessage = "A cidade pode ter no máximo 100 caracteres.")]
        string Cidade,

        [Required(ErrorMessage = "O estado (UF) é obrigatório.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "O estado deve ter exatamente 2 caracteres.")]
        string Estado
    );
}
