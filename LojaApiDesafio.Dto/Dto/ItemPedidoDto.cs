using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaApiDesafio.Dto.Dto
{
    public class ItemPedidoDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "O ProdutoId deve ser maior que zero.")]
        public int ProdutoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser pelo menos 1.")]
        public int Quantidade { get; set; }
    }
}
