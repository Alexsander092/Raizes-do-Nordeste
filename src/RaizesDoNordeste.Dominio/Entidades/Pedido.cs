using System;
using System.Collections.Generic;
using RaizesDoNordeste.Dominio.Enums;

namespace RaizesDoNordeste.Dominio.Entidades
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int UnidadeId { get; set; }
        public CanalPedido CanalPedido { get; set; }
        public StatusPedido Status { get; set; } = StatusPedido.AGUARDANDO_PAGAMENTO;
        public FormaPagamento FormaPagamento { get; set; }
        public decimal Total { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }

        public Usuario? Usuario { get; set; }
        public Unidade? Unidade { get; set; }
        public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }
}
