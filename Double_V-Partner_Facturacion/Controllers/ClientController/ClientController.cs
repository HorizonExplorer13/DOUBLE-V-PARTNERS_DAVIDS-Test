using Double_V_Partner_Facturacion.DTOs.Client;
using Double_V_Partner_Facturacion.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace Double_V_Partner_Facturacion.Controllers.ClientController
{
    [ApiController]
    [Route("Api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository clientRepository;

        public ClientController(IClientRepository clientRepository)
        {
            this.clientRepository = clientRepository;
        }

        [HttpGet]
        [Route("GetCLients")]
        public async Task<IActionResult> GetClients()
        {
            var response = await clientRepository.GetClients();
            return Ok(response);
        }


        [HttpPost]
        [Route("CreateClient")]
        public async Task<IActionResult> CreateClient([FromBody] ClientCreateRequestDTO client)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await clientRepository.CreateClient(client);

            return Ok("Registro de cliente exitoso");

        }

        [HttpPatch]
        [Route("UpdateClient/{clientId}")]
        public async Task<IActionResult> UpdateClient([FromRoute] int clientId, [FromBody] ClientUpdateRequestDTO clientUpdate)
        {

            await clientRepository.UpdateClientAsync(clientId, clientUpdate);
            return Ok();
        }
        [HttpDelete]
        [Route("Delete/{clientId}")]
        public async Task<IActionResult> Delete([FromRoute] int clientId)
        {
            await clientRepository.DeleteClientAsync(clientId);
            return Ok("Cliente eliminado exitosamente");
        }
    }
}
