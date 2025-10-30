using aiqfome.Application.Interfaces;
using aiqfome.Application.ViewModel;
using aiqfome.Domain.Models;
using aiqfome.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aiqfome.Application.Services
{
    public class ClienteAppService : IClienteAppService
    {
        private readonly IClienteService _service;

        public ClienteAppService(IClienteService service)
        {
            _service = service;
        }

        public async Task AdicionarCliente(ClienteViewModel pCliente)
        {
            var cliente = new Cliente{ Email = pCliente.Email, Nome = pCliente.Nome };
            await _service.Adicionar(cliente);
        }
    }
}
