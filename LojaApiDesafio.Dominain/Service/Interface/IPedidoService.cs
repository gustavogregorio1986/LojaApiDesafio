using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dto.Dto;

namespace LojaApiDesafio.Application.Services.Interface
{
    public interface IPedidoService
    {
        Task<Pedido> CriarPedidoAsync(CriarPedidoRequestDto request, CancellationToken ct = default);
        Task<List<Pedido>> ObterTodosAsync(CancellationToken ct = default);
        Task<Pedido?> ObterPorIdAsync(int id, CancellationToken ct = default);
        Task ConfirmarPagamentoAsync(int pedidoId, string gatewayTransacaoId, CancellationToken ct = default);
    }
}