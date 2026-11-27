using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaApiDesafio.Dominain.Service.Interface
{
    public interface IPagamentoGateway
    {
        Task<bool> AutorizarPagamentoAsync(int pedidoId, decimal valor);
    }
}
