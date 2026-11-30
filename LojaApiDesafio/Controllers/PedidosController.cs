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
        private readonly ILogger<PedidosController> _logger;

        public PedidosController(
            IPedidoService pedidoService,
            ILogger<PedidosController> logger)
        {
            _pedidoService = pedidoService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos(CancellationToken ct = default)
        {
            try
            {
                var pedidos = await _pedidoService.ObterTodosAsync(ct);
                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter a lista de pedidos.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensagem = "Erro interno ao carregar os pedidos.",
                    detalhe = ex.Message
                });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id, CancellationToken ct = default)
        {
            if (id <= 0)
                return BadRequest(new { mensagem = "O ID do pedido deve ser maior que zero." });

            try
            {
                var pedido = await _pedidoService.ObterPorIdAsync(id, ct);

                if (pedido is null)
                    return NotFound(new { mensagem = $"Pedido com ID {id} não encontrado." });

                return Ok(pedido);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter pedido {PedidoId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensagem = "Erro interno ao buscar o pedido.",
                    detalhe = ex.Message
                });
            }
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar pedido.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensagem = "Erro interno ao criar o pedido.",
                    detalhe = ex.Message
                });
            }
        }

        [HttpPatch("{id:int}/pagamento")]
        public async Task<IActionResult> ConfirmarPagamento(
            [FromRoute] int id,
            [FromBody] ConfirmarPagamentoRequest request,
            CancellationToken ct = default)
        {
            if (id <= 0)
                return BadRequest(new { mensagem = "O ID do pedido deve ser maior que zero." });

            if (request is null || string.IsNullOrWhiteSpace(request.GatewayTransacaoId))
                return BadRequest(new { mensagem = "Informe o GatewayTransacaoId." });

            try
            {
                await _pedidoService.ConfirmarPagamentoAsync(id, request.GatewayTransacaoId, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao confirmar pagamento do pedido {PedidoId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensagem = "Erro interno ao confirmar pagamento.",
                    detalhe = ex.Message
                });
            }
        }
    }
}