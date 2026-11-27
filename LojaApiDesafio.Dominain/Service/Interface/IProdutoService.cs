using LojaApiDesafio.Dominain.Domain;

namespace LojaApiDesafio.Service.Interface // ajuste para o namespace da sua camada Service
{
    public interface IProdutoService
    {
        Task<Produto?> ObterPorIdAsync(int id);
        Task<List<Produto>> ListarAsync();
        Task<Produto> AdicionarAsync(Produto produto);

        Task AtualizarAsync(int id, Produto produto);

        Task RemoverAsync(int id);
    }
}