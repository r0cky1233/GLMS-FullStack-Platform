using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GlmsApi.Models;
using GlmsApi.Repositories;

namespace GlmsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _clientRepo;

        public ClientsController(IClientRepository clientRepo)
        {
            _clientRepo = clientRepo;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _clientRepo.GetAllAsync();
            return Ok(clients);
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientRepo.GetByIdAsync(id);
            if (client == null)
                return NotFound(new { message = $"No client found with ID {id}." });

            return Ok(client);
        }

        // POST: api/clients
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Client client)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _clientRepo.CreateAsync(client);
            return CreatedAtAction(nameof(GetById), new { id = created.ClientId }, created);
        }

        // PUT: api/clients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Client client)
        {
            if (id != client.ClientId)
                return BadRequest(new { message = "ID in URL does not match ID in body." });

            var success = await _clientRepo.UpdateAsync(client);
            if (!success)
                return NotFound(new { message = $"No client found with ID {id}." });

            return NoContent();
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _clientRepo.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = $"No client found with ID {id}." });

            return NoContent();
        }
    }
}
