using LojaApiDesafio.Dominain.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaApiDesafio.Service.Services
{
    internal class PagamentoGateway : IPagamentoGateway
    {
        public Task<bool> AutorizarPagamentoAsync(int pedidoId, decimal valor)
        {
            var aprovado = valor > 0;
            return Task.FromResult(aprovado);
        }
    }
}
