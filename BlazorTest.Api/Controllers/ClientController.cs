using BlazorTest.Api.Services;
using BlazorTest.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlazorTest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Client>>> GetClients()
        {
            var clients = await _clientService.GetClientsAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetClient(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid client ID");

            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null)
                return NotFound($"Client with ID {id} not found");

            return Ok(client);
        }

        [HttpPost]
        public async Task<ActionResult<Client>> CreateClient(Client client)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdClient = await _clientService.AddClientAsync(client);
            return CreatedAtAction(nameof(GetClient), new { id = createdClient.Id }, createdClient);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Client>> UpdateClient(int id, Client client)
        {
            if (id != client.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingClient = await _clientService.GetClientByIdAsync(id);
            if (existingClient == null)
                return NotFound($"Client with ID {id} not found");

            var updatedClient = await _clientService.UpdateClientAsync(client);
            return Ok(updatedClient);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteClient(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid client ID");

            var success = await _clientService.DeleteClientAsync(id);
            if (!success)
                return NotFound($"Client with ID {id} not found");

            return NoContent();
        }
    }
}
