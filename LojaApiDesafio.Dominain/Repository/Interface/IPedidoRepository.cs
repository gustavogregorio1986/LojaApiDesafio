using LojaApiDesafio.Dominain.Domain;

namespace LojaApiDesafio.Dominain.Repository.Interface
{
    public interface IPedidoRepository
    {
        Task<Pedido?> ObterPorIdComItensAsync(int id);
        Task<Pedido?> ObterPorIdAsync(int id);
        Task<List<Pedido>> ObterTodosAsync();
        Task AdicionarAsync(Pedido pedido);
        Task AtualizarAsync(Pedido pedido);
    }
}