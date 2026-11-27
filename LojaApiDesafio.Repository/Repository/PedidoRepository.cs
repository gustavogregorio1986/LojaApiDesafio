using LojaApiDesafio.Data.Data;
using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dominain.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace LojaApiDesafio.Repository.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido?> ObterPorIdComItensAsync(int id)
        {
            return await _context.Pedidos
        .Include(p => p.Itens)
        .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pedido?> ObterPorIdAsync(int id)
        {
            return await _context.Pedidos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Pedido>> ObterTodosAsync()
        {
            return await _context.Pedidos
                .AsNoTracking()
                .Include(p => p.Itens)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }
    }
}