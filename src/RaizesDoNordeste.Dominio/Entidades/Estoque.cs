using System;

namespace RaizesDoNordeste.Dominio.Entidades
{
    public class Estoque
    {
        public int Id { get; set; }
        public int UnidadeId { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

        public Unidade? Unidade { get; set; }
        public Produto? Produto { get; set; }
    }
}
