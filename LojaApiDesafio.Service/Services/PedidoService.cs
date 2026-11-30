using LojaApiDesafio.Application.Services.Interface;
using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dominain.Repository.Interface;
using LojaApiDesafio.Dto.Dto;
using LojaApiDesafio.Repository.Repository;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LojaApiDesafio.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;

        public PedidoService(IPedidoRepository pedidoRepository, IProdutoRepository produtoRepository)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
        }

        public async Task<Pedido> CriarPedidoAsync(CriarPedidoRequestDto request, CancellationToken ct = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request), "Os dados do pedido são obrigatórios.");

            if (string.IsNullOrWhiteSpace(request.ClienteNome))
                throw new ArgumentException("O nome do cliente é obrigatório.", nameof(request.ClienteNome));

            if (string.IsNullOrWhiteSpace(request.ClienteEmail))
                throw new ArgumentException("O e-mail do cliente é obrigatório.", nameof(request.ClienteEmail));

            if (request.Itens is null || request.Itens.Count == 0)
                throw new ArgumentException("O pedido deve conter ao menos um item.", nameof(request.Itens));

            var itensAgrupados = request.Itens
                .GroupBy(i => i.ProdutoId)
                .Select(g => new
                {
                    ProdutoId = g.Key,
                    Quantidade = g.Sum(x => x.Quantidade)
                })
                .ToList();

            if (itensAgrupados.Any(i => i.ProdutoId <= 0 || i.Quantidade <= 0))
                throw new ArgumentException("Cada item deve informar um ProdutoId válido e quantidade maior que zero.");

            var pedido = new Pedido
            {
                ClienteNome = request.ClienteNome.Trim(),
                ClienteEmail = request.ClienteEmail.Trim(),
                DataCriacao = DateTime.UtcNow,
                Status = StatusPedido.AguardandoPagamento, // Ajuste conforme o enum do seu projeto
                Itens = new List<ItemPedido>()
            };

            decimal valorTotal = 0;

            foreach (var itemReq in itensAgrupados)
            {
                var produto = await _produtoRepository.ObterPorIdAsync(itemReq.ProdutoId);

                if (produto is null)
                    throw new InvalidOperationException($"Produto com ID {itemReq.ProdutoId} não encontrado.");

                if (produto.Estoque < itemReq.Quantidade)
                    throw new InvalidOperationException($"Estoque insuficiente para o produto '{produto.Nome}'.");

                produto.Estoque -= itemReq.Quantidade;
                valorTotal += produto.Preco * itemReq.Quantidade;

                pedido.Itens.Add(new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = itemReq.Quantidade,
                    PrecoUnitario = produto.Preco
                });
            }

            pedido.ValorTotal = valorTotal;

            // Mantém a assinatura que você mostrou no repositório
            await _pedidoRepository.AdicionarAsync(pedido);

            return pedido;
        }

        public async Task<List<Pedido>> ObterTodosAsync(CancellationToken ct = default)
        {
            return await _pedidoRepository.ObterTodosAsync();
        }

        public Task<Pedido?> ObterPorIdAsync(int id, CancellationToken ct = default)
        {
            return _pedidoRepository.ObterPorIdAsync(id);
        }

        public async Task ConfirmarPagamentoAsync(int pedidoId, string gatewayTransacaoId, CancellationToken ct = default)
        {
            var pedido = await _pedidoRepository.ObterPorIdAsync(pedidoId);
            if (pedido is null)
                throw new KeyNotFoundException($"Pedido {pedidoId} não encontrado.");

            pedido.ConfirmarPagamento(gatewayTransacaoId, StatusPedido.AguardandoPagamento); // ajuste para o status desejado do seu enum

            await _pedidoRepository.AtualizarAsync(pedido); // ajuste para o nome exato do método no seu repositório
        }
    }
}