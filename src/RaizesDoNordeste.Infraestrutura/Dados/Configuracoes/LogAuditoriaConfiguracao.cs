using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class LogAuditoriaConfiguracao : IEntityTypeConfiguration<LogAuditoria>
    {
        public void Configure(EntityTypeBuilder<LogAuditoria> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Acao).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Entidade).IsRequired().HasMaxLength(100);
            builder.Property(x => x.EntidadeId).IsRequired();
            builder.Property(x => x.DetalhesJson).HasMaxLength(2000);
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
