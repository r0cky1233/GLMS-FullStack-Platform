using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GlmsApi.Models;
using GlmsApi.Services;

namespace GlmsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        // Inject the Service Layer interface instead of the Repository directly
        private readonly IServiceRequestService _serviceRequestService;

        public ServiceRequestsController(IServiceRequestService serviceRequestService)
        {
            _serviceRequestService = serviceRequestService;
        }

        // GET: api/servicerequests
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests = await _serviceRequestService.GetAllWithDetailsAsync();
            return Ok(requests);
        }

        // GET: api/servicerequests/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);
            if (request == null)
                return NotFound(new { message = $"No service request found with ID {id}." });

            return Ok(request);
        }

        // POST: api/servicerequests
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServiceRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // The business rule check is cleanly encapsulated inside the service implementation layer
            var (canProceed, errorMessage) = await _serviceRequestService.CreateRequestAsync(request);
            if (!canProceed)
                return BadRequest(new { message = errorMessage });

            return CreatedAtAction(nameof(GetById), new { id = request.ServiceRequestId }, request);
        }

        // PUT: api/servicerequests/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ServiceRequest request)
        {
            if (id != request.ServiceRequestId)
                return BadRequest(new { message = "ID mismatch." });

            var success = await _serviceRequestService.UpdateAsync(request);
            if (!success)
                return NotFound(new { message = $"No service request found with ID {id}." });

            return NoContent();
        }
    }
}