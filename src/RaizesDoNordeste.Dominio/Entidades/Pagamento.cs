using System;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Dominio.Entidades
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public StatusPagamento Status { get; set; } = StatusPagamento.PENDENTE;
        public decimal Valor { get; set; }
        public string TransacaoExternaId { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public Pedido? Pedido { get; set; }
    }
}
