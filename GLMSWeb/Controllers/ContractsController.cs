using GLMSInfrastructure.DTOs;
using GLMSWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMSWeb.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ContractsApiService _api;
        private readonly ClientsApiService _clientsApi;

        public ContractsController(
            ContractsApiService api,
            ClientsApiService clientsApi)
        {
            _api = api;
            _clientsApi = clientsApi;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var contracts = await _api.GetContracts();
            return View(contracts);
        }

        // GET: Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new ContractDto());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractDto contract, IFormFile agreementFile)
        {
            if (agreementFile != null && agreementFile.Length > 0)
            {
                var fileName = Path.GetFileName(agreementFile.FileName);
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                Directory.CreateDirectory(folder);

                var path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await agreementFile.CopyToAsync(stream);
                }

                contract.SignedAgreementPath = "/uploads/" + fileName;
            }

            var success = await _api.CreateContract(contract);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create contract");

                await LoadDropdowns(contract.ClientId);
                return View(contract);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns(int? selectedClientId = null)
        {
            var clients = await _clientsApi.GetClients();

            ViewBag.ClientId = new SelectList(clients, "Id", "Name", selectedClientId);
        }
    }
}