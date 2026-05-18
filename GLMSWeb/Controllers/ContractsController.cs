using GLMSInfrastructure.Data;
using GLMSInfrastructure.Models;
using GLMSInfrastructure.Models.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GLMSWeb.Controllers
{
    public class ContractsController : Controller
    {
        private readonly GLMSDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ContractsController(GLMSDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Contracts
        public IActionResult Index()
        {
            var contracts = _context.Contracts
                .Include(c => c.Client);

            return View(contracts.ToList());
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name");

            ViewData["StatusList"] = new SelectList(
                Enum.GetValues(typeof(ContractStatus))
            );

            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Contract contract,
            IFormFile agreementFile)
        {
            if (agreementFile != null)
            {
                var extension = Path.GetExtension(agreementFile.FileName).ToLower();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("", "Only PDF files are allowed.");
                }
            }

            if (ModelState.IsValid)
            {
                if (agreementFile != null)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

                    var uniqueFileName = Guid.NewGuid() + "_" + agreementFile.FileName;

                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await agreementFile.CopyToAsync(stream);
                    }

                    contract.SignedAgreementPath = "/uploads/" + uniqueFileName;
                }

                _context.Add(contract);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] = new SelectList(
                _context.Clients,
                "Id",
                "Name",
                contract.ClientId
            );

            return View(contract);
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return NotFound();

            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);

            ViewData["StatusList"] = new SelectList(
                Enum.GetValues(typeof(ContractStatus)),
                contract.Status
            );

            return View(contract);
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract)
        {
            if (id != contract.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contract);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Contracts.Any(e => e.Id == contract.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] = new SelectList(
                _context.Clients,
                "Id",
                "Name",
                contract.ClientId
            );

            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null) return NotFound();

            return View(contract);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract != null)
                _context.Contracts.Remove(contract);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}