using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GlmsApi.Models;
using GlmsApi.Services;

namespace GlmsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _contractService;

        public ContractsController(IContractService contractService)
        {
            _contractService = contractService;
        }

        // GET: api/contracts
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status = null)
        {
            // Using the precise repository-style naming pattern your service mirrors
            var contracts = await _contractService.GetAllWithClientAsync();

            if (!string.IsNullOrWhiteSpace(status))
                contracts = contracts.Where(c => c.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

            return Ok(contracts);
        }

        // GET: api/contracts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _contractService.GetByIdAsync(id);
            if (contract == null)
                return NotFound(new { message = $"No contract found with ID {id}." });

            return Ok(contract);
        }

        // POST: api/contracts
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Contract contract)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _contractService.CreateAsync(contract);
            return CreatedAtAction(nameof(GetById), new { id = created.ContractId }, created);
        }

        // PATCH: api/contracts/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var allowed = new[] { "Active", "Expired", "On Hold" };
            if (!allowed.Contains(status))
                return BadRequest(new { message = "Status must be one of: Active, Expired, On Hold." });

            var success = await _contractService.UpdateStatusAsync(id, status);
            if (!success)
                return NotFound(new { message = $"No contract found with ID {id}." });

            return Ok(new { message = $"Contract {id} status changed to '{status}'." });
        }

        // DELETE: api/contracts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _contractService.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = $"No contract found with ID {id}." });

            return NoContent();
        }
    }
}
