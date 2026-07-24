using System;

namespace RaizesDoNordeste.Dominio.Entidades
{
    public class LogAuditoria
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Acao { get; set; } = string.Empty;
        public string Entidade { get; set; } = string.Empty;
        public int EntidadeId { get; set; }
        public string DetalhesJson { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public Usuario? Usuario { get; set; }
    }
}
