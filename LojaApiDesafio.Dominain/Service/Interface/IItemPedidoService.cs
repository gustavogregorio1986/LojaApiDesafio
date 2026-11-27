using LojaApiDesafio.Dominain.Domain;

namespace LojaApiDesafio.Application.Services.Interface
{
    public interface IItemPedidoService
    {
        Task<ItemPedido> AdicionarAsync(ItemPedido item, CancellationToken ct = default);
        Task<List<ItemPedido>> ObterPorPedidoIdAsync(int pedidoId, CancellationToken ct = default);
        Task<ItemPedido?> ObterPorIdAsync(int id, CancellationToken ct = default);
        Task RemoverAsync(int id, CancellationToken ct = default);
    }
}