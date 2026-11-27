using LojaApiDesafio.Application.Services.Interface;
using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dominain.Repository.Interface;
using LojaApiDesafio.Dto.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LojaApiDesafio.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoService(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        public async Task<Pedido> CriarPedidoAsync(CriarPedidoRequestDto request, CancellationToken ct = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var pedido = new Pedido
            {
                DataCriacao = DateTime.UtcNow,
                ClienteNome = request.ClienteNome,
                ClienteEmail = request.ClienteEmail,
                Status = StatusPedido.AguardandoPagamento,
                GatewayTransacaoId = null
            };
            await _pedidoRepository.AdicionarAsync(pedido);
            return pedido;
        }

        public Task<List<Pedido>> ObterTodosAsync(CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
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