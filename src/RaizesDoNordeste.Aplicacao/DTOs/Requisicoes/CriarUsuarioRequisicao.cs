using System.ComponentModel.DataAnnotations;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Aplicacao.DTOs.Requisicoes
{
    public record CriarUsuarioRequisicao(
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        string Nome,

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        string Email,

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 50 caracteres.")]
        string Senha,

        [Required(ErrorMessage = "O perfil é obrigatório.")]
        [EnumDataType(typeof(PerfilUsuario), ErrorMessage = "Perfil inválido.")]
        PerfilUsuario? Perfil,

        [Required(ErrorMessage = "O consentimento LGPD é obrigatório.")]
        bool ConsentimentoLgpd
    );
}
