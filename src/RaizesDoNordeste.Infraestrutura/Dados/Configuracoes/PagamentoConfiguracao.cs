using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class PagamentoConfiguracao : IEntityTypeConfiguration<Pagamento>
    {
        public void Configure(EntityTypeBuilder<Pagamento> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasConversion<string>().IsRequired().HasMaxLength(50);
            builder.Property(x => x.Valor).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.TransacaoExternaId).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Mensagem).HasMaxLength(250);
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasOne(x => x.Pedido)
                .WithMany()
                .HasForeignKey(x => x.PedidoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
