using LojaApiDesafio.Application.Services.Interface;
using LojaApiDesafio.Dto.Dto;
using Microsoft.AspNetCore.Mvc;

namespace LojaApiDesafio.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos(CancellationToken ct = default)
        {
            var pedidos = await _pedidoService.ObterTodosAsync(ct);
            return Ok(pedidos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id, CancellationToken ct = default)
        {
            if (id <= 0)
                return BadRequest(new { mensagem = "O ID do pedido deve ser maior que zero." });

            var pedido = await _pedidoService.ObterPorIdAsync(id, ct);

            if (pedido is null)
                return NotFound(new { mensagem = $"Pedido com ID {id} não encontrado." });

            return Ok(pedido);
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarPedidoRequestDto request, CancellationToken ct = default)
        {
            if (request is null || request.Itens is null || request.Itens.Count == 0)
                return BadRequest(new { mensagem = "Informe os dados do cliente e ao menos um item." });

            try
            {
                var pedidoCriado = await _pedidoService.CriarPedidoAsync(request, ct);
                return CreatedAtAction(nameof(ObterPorId), new { id = pedidoCriado.Id }, pedidoCriado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // No PedidosController.cs
        [HttpPatch("{id:int}/pagamento")]
        public async Task<IActionResult> ConfirmarPagamento(
            [FromRoute] int id,
            [FromBody] ConfirmarPagamentoRequest request,
            CancellationToken ct)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.GatewayTransacaoId))
                return BadRequest(new { mensagem = "Informe o GatewayTransacaoId." });

            await _pedidoService.ConfirmarPagamentoAsync(id, request.GatewayTransacaoId, ct);
            return NoContent();
        }
    }
}