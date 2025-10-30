using aiqfome.Domain.Models;
using aiqfome.Domain.Repositories.Interfaces;
using aiqfome.Domain.Services;

namespace aiqfome.DomainServices.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task Adicionar(Cliente cliente)
        {
            await _repository.Adicionar(cliente); 
        }

        public async Task Atualizar(Cliente cliente)
        {
            var _cliente = await _repository.Obter(cliente.Email);
            if(_cliente == null)
               throw new Exception("Cliente não encontrado");

            _cliente.Email = cliente.Email;
            _cliente.Nome = cliente.Nome;
            
            await _repository.Atualizar(_cliente);
        }

        public async Task Excluir(string email)
        {
            var _cliente = await _repository.Obter(email);
            if (_cliente == null)
                throw new Exception("Cliente não encontrado");

            await _repository.Remover(email);
        }

        public async Task<Cliente> ObterPorEmail(string email)
        {
            return await _repository.Obter(email);
        }
    }
}
