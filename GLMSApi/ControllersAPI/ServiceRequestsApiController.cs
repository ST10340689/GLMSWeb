using GLMSInfrastructure.Data;
using GLMSInfrastructure.DTOs;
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
        public async Task<IActionResult> GetAll()
        {
            var requests = await _context.ServiceRequests
                .AsNoTracking()
                .Select(r => new ServiceRequestDto
                {
                    Id = r.Id,
                    ContractId = r.ContractId,
                    Description = r.Description,
                    CostUSD = r.CostUSD,
                    CostZAR = r.CostZAR,
                    ExchangeRate = r.ExchangeRate
                })
                .ToListAsync();

            return Ok(requests);
        }

        // GET: api/servicerequests/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var request = await _context.ServiceRequests
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new ServiceRequestDto
                {
                    Id = r.Id,
                    ContractId = r.ContractId,
                    Description = r.Description,
                    CostUSD = r.CostUSD,
                    CostZAR = r.CostZAR,
                    ExchangeRate = r.ExchangeRate
                })
                .FirstOrDefaultAsync();

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        // POST: api/servicerequests
        [HttpPost]
        public async Task<IActionResult> Create(ServiceRequestDto dto)
        {
            var request = new ServiceRequest
            {
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUSD = dto.CostUSD,
                CostZAR = dto.CostZAR,
                ExchangeRate = dto.ExchangeRate
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            dto.Id = request.Id;

            return CreatedAtAction(nameof(Get), new { id = request.Id }, dto);
        }

        // PUT: api/servicerequests/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ServiceRequestDto dto)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            request.ContractId = dto.ContractId;
            request.Description = dto.Description;
            request.CostUSD = dto.CostUSD;
            request.CostZAR = dto.CostZAR;
            request.ExchangeRate = dto.ExchangeRate;

            await _context.SaveChangesAsync();

            return Ok(dto);
        }

        // DELETE: api/servicerequests/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
                return NotFound();

            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}