using aiqfome.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace aiqfome.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteAppService _appService;

        public ClienteController(IClienteAppService appService)
        {
            _appService = appService;
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarCliente([FromBody] Application.ViewModel.ClienteViewModel cliente)
        {
            await _appService.AdicionarCliente(cliente);
            return Ok();
        }
    }
}
