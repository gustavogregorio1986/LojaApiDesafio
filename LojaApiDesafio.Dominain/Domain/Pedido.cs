using System;
using System.Collections.Generic;

namespace LojaApiDesafio.Dominain.Domain
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public string ClienteNome { get; set; } = string.Empty;
        public string ClienteEmail { get; set; } = string.Empty;
        public decimal ValorTotal { get; set; }
        public string? GatewayTransacaoId { get; set; }
        public StatusPedido Status { get; set; }
        public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();

        public void ConfirmarPagamento(string gatewayTransacaoId, StatusPedido novoStatus)
        {
            if (string.IsNullOrWhiteSpace(gatewayTransacaoId))
                throw new ArgumentException("GatewayTransacaoId é obrigatório.", nameof(gatewayTransacaoId));

            GatewayTransacaoId = gatewayTransacaoId.Trim();
            Status = novoStatus;
        }
    }
}