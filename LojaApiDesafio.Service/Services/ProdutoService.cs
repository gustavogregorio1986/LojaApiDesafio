using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dominain.Repository.Interface;
using LojaApiDesafio.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace LojaApiDesafio.Service // ajuste para o namespace da sua camada Service
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            return await _produtoRepository.ObterPorIdAsync(id);
        }

        public async Task<List<Produto>> ListarAsync()
        {
            return await _produtoRepository.ListarAsync();
        }

        public async Task<Produto> AdicionarAsync(Produto produto)
        {
            await _produtoRepository.AdicionarAsync(produto);
            return produto;
        }

        public async Task AtualizarAsync(int id, Produto produto)
        {
            var existente = await _produtoRepository.ObterPorIdAsync(id)
                ?? throw new KeyNotFoundException($"Produto {id} não encontrado.");

            existente.Nome = produto.Nome;
            existente.Descricao = produto.Descricao;
            existente.Preco = produto.Preco;
            existente.Estoque = produto.Estoque;

            await _produtoRepository.AtualizarAsync(existente);
        }

        public async Task RemoverAsync(int id)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(id);
            if (produto is null)
                throw new KeyNotFoundException($"Produto {id} não encontrado.");

            try
            {
                await _produtoRepository.RemoverAsync(produto);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "Não é possível excluir este produto porque ele já está vinculado a pedidos registrados.",
                    ex);
            }
        }
    }
}