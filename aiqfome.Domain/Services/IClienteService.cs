using aiqfome.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aiqfome.Domain.Services
{
    public interface IClienteService
    {
        Task Adicionar(Cliente cliente);
        Task Atualizar(Cliente cliente);
        Task Excluir(string email);
        Task<Cliente> ObterPorEmail(string email);

    }
}
