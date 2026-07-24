using System;
using System.Collections.Generic;

namespace RaizesDoNordeste.Dominio.Entidades
{
    public class Fidelidade
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int PontosAcumulados { get; set; }
        public int PontosUtilizados { get; set; }
        public int SaldoPontos { get; set; }
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

        public Usuario? Usuario { get; set; }
        public List<HistoricoFidelidade> Historicos { get; set; } = new List<HistoricoFidelidade>();
    }
}
