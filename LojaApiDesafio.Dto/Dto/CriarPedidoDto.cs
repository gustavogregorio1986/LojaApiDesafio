using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaApiDesafio.Dto.Dto
{
    public class CriarPedidoDto
    {
        [MinLength(1, ErrorMessage = "O pedido deve ter pelo menos um item.")]
        public List<ItemPedidoDto> Itens { get; set; } = new();
    }
}
