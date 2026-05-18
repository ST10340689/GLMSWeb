using GLMSInfrastructure.Data;
using GLMSInfrastructure.Models;
using GLMSInfrastructure.Models.Enums;
using GLMSInfrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace GLMSWeb.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly GLMSDbContext _context;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(
            GLMSDbContext context,
            CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index(string search, ServiceRequestStatus? status)
        {
            var requests = _context.ServiceRequests
                .Include(s => s.Contract)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                requests = requests.Where(x =>
                    x.Description.Contains(search) ||
                    x.Contract.ServiceLevel.Contains(search));
            }

            if (status.HasValue)
            {
                requests = requests.Where(x => x.Status == status.Value);
            }

            return View(await requests.ToListAsync());
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null) return NotFound();

            return View(serviceRequest);
        }

        // GET: Create
        public IActionResult Create()
        {
            LoadContractsDropdown();

            ViewData["StatusList"] = new SelectList(
                Enum.GetValues(typeof(ServiceRequestStatus))
            );

            return View();
        }


        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest serviceRequest)
        {
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "Selected contract does not exist.");
            }
            else if (contract.Status == ContractStatus.Expired ||
                     contract.Status == ContractStatus.OnHold)
            {
                ModelState.AddModelError("", "Contract is not active.");
            }

            if (!ModelState.IsValid)
            {
                LoadContractsDropdown(serviceRequest.ContractId);

                ViewData["StatusList"] = new SelectList(
                    Enum.GetValues(typeof(ServiceRequestStatus))
                );

                return View(serviceRequest);
            }

            var rate = await _currencyService.GetUsdToZarRate();

            serviceRequest.ExchangeRate = rate;
            serviceRequest.CostZAR = serviceRequest.CostUSD * rate;

            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests.FindAsync(id);
            if (serviceRequest == null) return NotFound();

            LoadContractsDropdown(serviceRequest.ContractId);

            ViewData["StatusList"] = new SelectList(
                Enum.GetValues(typeof(ServiceRequestStatus)),
                serviceRequest.Status
            );
            return View(serviceRequest);
        }
        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequest serviceRequest)
        {
            if (id != serviceRequest.Id)
                return NotFound();

            
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "Selected contract does not exist.");
            }
            else if (contract.Status == ContractStatus.Expired ||
                     contract.Status == ContractStatus.OnHold)
            {
                ModelState.AddModelError("", "Cannot update Service Request. Contract is inactive.");
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var exchangeRate = await _currencyService.GetUsdToZarRate();
                    serviceRequest.ExchangeRate = exchangeRate;
                    serviceRequest.CostZAR = serviceRequest.CostUSD * exchangeRate;

                    
                    _context.Update(serviceRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceRequestExists(serviceRequest.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            
            LoadContractsDropdown(serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null) return NotFound();

            return View(serviceRequest);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest != null)
                _context.ServiceRequests.Remove(serviceRequest);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Helper: Dropdown
        private void LoadContractsDropdown(int? selected = null)
        {
            var contracts = _context.Contracts
                .Select(c => new
                {
                    c.Id,
                    Display = $"Contract {c.Id} - {c.ServiceLevel} - {c.Status}"
                });

            ViewData["ContractId"] = new SelectList(contracts, "Id", "Display", selected);
        }

        private bool ServiceRequestExists(int id)
        {
            return _context.ServiceRequests.Any(e => e.Id == id);
        }
    }
}