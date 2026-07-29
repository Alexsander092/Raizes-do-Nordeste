using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RaizesDoNordeste.Dominio.Entidades;

namespace RaizesDoNordeste.Infraestrutura.Dados.Configuracoes
{
    public class HistoricoFidelidadeConfiguracao : IEntityTypeConfiguration<HistoricoFidelidade>
    {
        public void Configure(EntityTypeBuilder<HistoricoFidelidade> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Pontos).IsRequired();
            builder.Property(x => x.Tipo).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Descricao).IsRequired().HasMaxLength(250);
            builder.Property(x => x.CriadoEm).IsRequired();
        }
    }
}
