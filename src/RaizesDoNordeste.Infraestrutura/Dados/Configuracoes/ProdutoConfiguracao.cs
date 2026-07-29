using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class ProdutoConfiguracao : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Descricao).HasMaxLength(500);
            builder.Property(x => x.Preco).IsRequired().HasPrecision(18, 2);
            builder.Property(x => x.Categoria).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Ativo).IsRequired();
            builder.Property(x => x.CriadoEm).IsRequired();
        }
    }
}
