using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.SenhaHash).IsRequired().HasMaxLength(250);
            builder.Property(x => x.Perfil).HasConversion<string>().IsRequired().HasMaxLength(50);
            builder.Property(x => x.ConsentimentoLgpd).IsRequired();
            builder.Property(x => x.DataConsentimento).IsRequired();
            builder.Property(x => x.CriadoEm).IsRequired();
        }
    }
}
