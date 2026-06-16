using GLMSInfrastructure.DTOs;
using GLMSWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMSWeb.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ContractsApiService _api;

        public ContractsController(ContractsApiService api)
        {
            _api = api;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var contracts = await _api.GetContracts();
            return View(contracts);
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var contract = (await _api.GetContracts())
                .FirstOrDefault(c => c.Id == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        public async Task<IActionResult> Create(ContractDto contract)
        {
            var success = await _api.CreateContract(contract);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create contract via API");
                return View(contract);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}