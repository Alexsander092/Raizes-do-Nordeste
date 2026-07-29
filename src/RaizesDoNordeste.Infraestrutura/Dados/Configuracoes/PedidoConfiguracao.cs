using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class PedidoConfiguracao : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CanalPedido).HasConversion<string>().IsRequired().HasMaxLength(50);
            builder.Property(x => x.Status).HasConversion<string>().IsRequired().HasMaxLength(50);
            builder.Property(x => x.FormaPagamento).HasConversion<string>().IsRequired().HasMaxLength(50);
            builder.Property(x => x.Total).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Unidade)
                .WithMany()
                .HasForeignKey(x => x.UnidadeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Itens)
                .WithOne(x => x.Pedido)
                .HasForeignKey(x => x.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
