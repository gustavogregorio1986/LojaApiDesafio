using LojaApiDesafio.Application.Services.Interface;
using LojaApiDesafio.Dominain.Domain;
using Microsoft.AspNetCore.Mvc;

namespace LojaApiDesafio.API.Controllers
{
    [ApiController]
    [Route("api/pedidos/{pedidoId:int}/itens")]
    public class ItensPedidoController : ControllerBase
    {
        private readonly IItemPedidoService _itemPedidoService;

        public ItensPedidoController(IItemPedidoService itemPedidoService)
        {
            _itemPedidoService = itemPedidoService;
        }

        [HttpPost]
        public async Task<IActionResult> Adicionar(int pedidoId, [FromBody] ItemPedido item, CancellationToken ct)
        {
            try
            {
                item.PedidoId = pedidoId;
                var criado = await _itemPedidoService.AdicionarAsync(item, ct);
                return CreatedAtAction(nameof(ObterPorId), new { pedidoId, id = criado.Id }, criado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterPorPedido(int pedidoId, CancellationToken ct)
        {
            try
            {
                var itens = await _itemPedidoService.ObterPorPedidoIdAsync(pedidoId, ct);
                return Ok(itens);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int pedidoId, int id, CancellationToken ct)
        {
            var item = await _itemPedidoService.ObterPorIdAsync(id, ct);
            if (item is null || item.PedidoId != pedidoId)
                return NotFound(new { mensagem = $"Item {id} não encontrado para o pedido {pedidoId}." });

            return Ok(item);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remover(int pedidoId, int id, CancellationToken ct)
        {
            try
            {
                var item = await _itemPedidoService.ObterPorIdAsync(id, ct);
                if (item is null || item.PedidoId != pedidoId)
                    return NotFound(new { mensagem = $"Item {id} não encontrado para o pedido {pedidoId}." });

                await _itemPedidoService.RemoverAsync(id, ct);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }
    }
}