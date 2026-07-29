using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class FidelidadeConfiguracao : IEntityTypeConfiguration<Fidelidade>
    {
        public void Configure(EntityTypeBuilder<Fidelidade> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PontosAcumulados).IsRequired();
            builder.Property(x => x.PontosUtilizados).IsRequired();
            builder.Property(x => x.SaldoPontos).IsRequired();
            builder.Property(x => x.AtualizadoEm).IsRequired();

            builder.HasIndex(x => x.UsuarioId).IsUnique();

            builder.HasOne(x => x.Usuario)
                .WithOne()
                .HasForeignKey<Fidelidade>(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Historicos)
                .WithOne(x => x.Fidelidade)
                .HasForeignKey(x => x.FidelidadeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
