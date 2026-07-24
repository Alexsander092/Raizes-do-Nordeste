using System;

namespace RaizesDoNordeste.Dominio.Entidades
{
    public class HistoricoFidelidade
    {
        public int Id { get; set; }
        public int FidelidadeId { get; set; }
        public int Pontos { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public Fidelidade? Fidelidade { get; set; }
    }
}
