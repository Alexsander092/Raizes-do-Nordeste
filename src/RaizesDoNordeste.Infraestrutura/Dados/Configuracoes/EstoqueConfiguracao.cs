using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class EstoqueConfiguracao : IEntityTypeConfiguration<Estoque>
    {
        public void Configure(EntityTypeBuilder<Estoque> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantidade).IsRequired();
            builder.Property(x => x.AtualizadoEm).IsRequired();

            builder.HasIndex(x => new { x.UnidadeId, x.ProdutoId }).IsUnique();

            builder.HasOne(x => x.Unidade)
                .WithMany()
                .HasForeignKey(x => x.UnidadeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Produto)
                .WithMany()
                .HasForeignKey(x => x.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
