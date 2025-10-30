using aiqfome.Application.ViewModel;

namespace aiqfome.Application.Interfaces
{
    public interface IClienteAppService
    {
        Task AdicionarCliente(ClienteViewModel cliente);
    }
}
