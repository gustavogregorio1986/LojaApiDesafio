using LojaApiDesafio.Application.Services.Interface;
using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dominain.Repository.Interface;

namespace LojaApiDesafio.Application.Services
{
    public class ItemPedidoService : IItemPedidoService
    {
        private readonly IItemPedidoRepository _itemPedidoRepository;

        public ItemPedidoService(IItemPedidoRepository itemPedidoRepository)
        {
            _itemPedidoRepository = itemPedidoRepository;
        }

        public async Task<ItemPedido> AdicionarAsync(ItemPedido item, CancellationToken ct = default)
        {
            if (item is null)
                throw new ArgumentNullException(nameof(item));

            if (item.PedidoId <= 0 || item.ProdutoId <= 0 || item.Quantidade <= 0)
                throw new ArgumentException("PedidoId, ProdutoId e Quantidade devem ser maiores que zero.");

            // Garante que o EF Core não tente inserir um objeto Produto novo junto com o item
            item.Produto = null;

            await _itemPedidoRepository.AdicionarAsync(item, ct);
            return item;
        }

        public async Task<List<ItemPedido>> ObterPorPedidoIdAsync(int pedidoId, CancellationToken ct = default)
        {
            if (pedidoId <= 0)
                throw new ArgumentException("O Id do pedido deve ser maior que zero.", nameof(pedidoId));

            return await _itemPedidoRepository.ObterPorPedidoIdAsync(pedidoId, ct);
        }

        public async Task<ItemPedido?> ObterPorIdAsync(int id, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("O Id do item deve ser maior que zero.", nameof(id));

            return await _itemPedidoRepository.ObterPorIdAsync(id, ct);
        }

        public async Task RemoverAsync(int id, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("O Id do item deve ser maior que zero.", nameof(id));

            var item = await _itemPedidoRepository.ObterPorIdAsync(id, ct);
            if (item is null)
                throw new KeyNotFoundException($"Item com Id {id} não encontrado.");

            await _itemPedidoRepository.RemoverAsync(item, ct);
        }
    }
}