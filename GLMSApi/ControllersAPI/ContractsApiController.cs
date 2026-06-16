using GLMSInfrastructure.Data;
using GLMSInfrastructure.DTOs;
using GLMSInfrastructure.Models;
using GLMSInfrastructure.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMSApi.Controllers
{
    [ApiController]
    [Route("api/contracts")]
    public class ContractsApiController : ControllerBase
    {
        private readonly GLMSDbContext _context;

        public ContractsApiController(GLMSDbContext context)
        {
            _context = context;
        }

        // GET: api/contracts
        [HttpGet]
        public async Task<IActionResult> GetContracts()
        {
            var contracts = await _context.Contracts
                .AsNoTracking()
                .Select(c => new ContractDto
                {
                    Id = c.Id,
                    ClientId = c.ClientId,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    ServiceLevel = c.ServiceLevel,
                    Status = c.Status,
                    SignedAgreementPath = c.SignedAgreementPath
                })
                .ToListAsync();

            return Ok(contracts);
        }

        // GET: api/contracts/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContract(int id)
        {
            var contract = await _context.Contracts
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new ContractDto
                {
                    Id = c.Id,
                    ClientId = c.ClientId,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    ServiceLevel = c.ServiceLevel,
                    Status = c.Status,
                    SignedAgreementPath = c.SignedAgreementPath
                })
                .FirstOrDefaultAsync();

            if (contract == null)
                return NotFound();

            return Ok(contract);
        }

        // POST: api/contracts
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] ContractDto dto)
        {
            if (dto == null)
                return BadRequest("Contract cannot be null");

            var clientExists = await _context.Clients.AnyAsync(c => c.Id == dto.ClientId);

            if (!clientExists)
                return BadRequest("Invalid ClientId");

            var contract = new Contract
            {
                ClientId = dto.ClientId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ServiceLevel = dto.ServiceLevel,

                // API controls business rule
                Status = ContractStatus.Draft,

                SignedAgreementPath = dto.SignedAgreementPath
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            var result = new ContractDto
            {
                Id = contract.Id,
                ClientId = contract.ClientId,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                ServiceLevel = contract.ServiceLevel,
                Status = contract.Status,
                SignedAgreementPath = contract.SignedAgreementPath
            };

            return CreatedAtAction(nameof(GetContract), new { id = contract.Id }, result);
        }
    }
}