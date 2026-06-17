using GLMSInfrastructure.Data;
using GLMSInfrastructure.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMSApi.Controllers
{
    [ApiController]
    [Route("api/servicerequests")]
    public class ServiceRequestsApiController : ControllerBase
    {
        private readonly GLMSDbContext _context;

        public ServiceRequestsApiController(GLMSDbContext context)
        {
            _context = context;
        }

        // GET: api/servicerequests
        [HttpGet]
        public async Task<IActionResult> GetServiceRequests()
        {
            // Added .Include(r => r.Contract) to load the related data
            var requests = await _context.ServiceRequests
                .Include(r => r.Contract)
                .AsNoTracking()
                .ToListAsync();

            return Ok(requests);
        }

        // GET: api/servicerequests/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceRequest(int id)
        {
            // Added .Include(r => r.Contract) here as well
            var request = await _context.ServiceRequests
                .Include(r => r.Contract)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        // POST: api/servicerequests
        [HttpPost]
        public async Task<IActionResult> CreateServiceRequest([FromBody] ServiceRequest request)
        {
            if (request == null)
                return BadRequest("Service request cannot be null");

            var contractExists = await _context.Contracts.AnyAsync(c => c.Id == request.ContractId);
            if (!contractExists)
                return BadRequest("Invalid ContractId");

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetServiceRequest), new { id = request.Id }, request);
        }
    }
}