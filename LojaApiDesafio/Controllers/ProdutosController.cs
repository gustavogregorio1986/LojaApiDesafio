using LojaApiDesafio.Dominain.Domain;
using LojaApiDesafio.Dto.Dto;
using LojaApiDesafio.Service.Interface;
using Microsoft.AspNetCore.Mvc;
// Ajusta os namespaces abaixo conforme as pastas do teu projeto:
// using LojaApiDesafio.Application.Services.Interface;
// using LojaApiDesafio.Application.DTOs;

namespace LojaApiDesafio.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutosController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var produtos = await _produtoService.ListarAsync();
            return Ok(produtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var produto = await _produtoService.ObterPorIdAsync(id);

            if (produto is null)
                return NotFound(new { mensagem = $"Produto com ID {id} não encontrado." });

            return Ok(produto);
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] ProdutoDto produtoDto)
        {
            if (produtoDto is null)
                return BadRequest(new { mensagem = "Dados do produto inválidos." });

            var produto = new Produto
            {
                Nome = produtoDto.Nome,
                Descricao = produtoDto.Descricao,
                Preco = produtoDto.Preco,
                Estoque = produtoDto.Estoque
            };

            var produtoCriado = await _produtoService.AdicionarAsync(produto);

            return CreatedAtAction(nameof(ObterPorId), new { id = produtoCriado.Id }, produtoCriado);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoDto produtoDto)
        {
            if (produtoDto is null)
                return BadRequest(new { mensagem = "Dados do produto inválidos." });

            var produto = new Produto
            {
                Id = id,
                Nome = produtoDto.Nome,
                Descricao = produtoDto.Descricao,
                Preco = produtoDto.Preco,
                Estoque = produtoDto.Estoque
            };

            try
            {
                await _produtoService.AtualizarAsync(id, produto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                await _produtoService.RemoverAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }
    }
}