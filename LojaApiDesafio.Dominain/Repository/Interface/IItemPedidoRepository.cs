using LojaApiDesafio.Dominain.Domain;

namespace LojaApiDesafio.Dominain.Repository.Interface
{
    public interface IItemPedidoRepository
    {
        Task AdicionarAsync(ItemPedido item, CancellationToken ct = default);
        Task<List<ItemPedido>> ObterPorPedidoIdAsync(int pedidoId, CancellationToken ct = default);
        Task<ItemPedido?> ObterPorIdAsync(int id, CancellationToken ct = default);
        Task RemoverAsync(ItemPedido item, CancellationToken ct = default);
    }
}