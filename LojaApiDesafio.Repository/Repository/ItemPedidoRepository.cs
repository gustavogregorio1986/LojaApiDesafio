using LojaApiDesafio.Data.Data;
using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dominain.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace LojaApiDesafio.Repository.Repository
{
    public class ItemPedidoRepository : IItemPedidoRepository
    {
        private readonly AppDbContext _context;

        public ItemPedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(ItemPedido item, CancellationToken ct = default)
        {
            if (item is null)
                throw new ArgumentNullException(nameof(item));

            if (item.PedidoId <= 0 || item.ProdutoId <= 0 || item.Quantidade <= 0)
                throw new ArgumentException("PedidoId, ProdutoId e Quantidade devem ser maiores que zero.");

            var existePedido = await _context.Pedidos
                .AsNoTracking()
                .AnyAsync(p => p.Id == item.PedidoId, ct);

            if (!existePedido)
                throw new ArgumentException($"Pedido com Id {item.PedidoId} não encontrado.");

            var existeProduto = await _context.Produtos
                .AsNoTracking()
                .AnyAsync(p => p.Id == item.ProdutoId, ct);

            if (!existeProduto)
                throw new ArgumentException($"Produto com Id {item.ProdutoId} não encontrado.");

            // Garante nova inserção e evita que o EF Core tente anexar/inserir um Produto novo
            item.Id = 0;
            item.Produto = null;

            await _context.ItemPedidos.AddAsync(item, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<ItemPedido>> ObterPorPedidoIdAsync(int pedidoId, CancellationToken ct = default)
        {
            return await _context.ItemPedidos
                .AsNoTracking()
                .Include(i => i.Produto)
                .Where(i => i.PedidoId == pedidoId)
                .ToListAsync(ct);
        }

        public async Task<ItemPedido?> ObterPorIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.ItemPedidos
                .AsNoTracking()
                .Include(i => i.Produto)
                .FirstOrDefaultAsync(i => i.Id == id, ct);
        }

        public async Task RemoverAsync(ItemPedido item, CancellationToken ct = default)
        {
            _context.ItemPedidos.Remove(item);
            await _context.SaveChangesAsync(ct);
        }
    }
}