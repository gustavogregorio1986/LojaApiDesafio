using LojaApiDesafio.Dominain.Domain;

namespace LojaApiDesafio.Dominain.Repository.Interface
{
    public interface IProdutoRepository
    {
        Task<Produto?> ObterPorIdAsync(int id);
        Task<List<Produto>> ListarAsync();
        Task AdicionarAsync(Produto produto);
        Task AtualizarAsync(Produto produto);
        Task RemoverAsync(Produto produto);
    }
}