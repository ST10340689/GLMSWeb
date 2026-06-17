using GLMSInfrastructure.Models;
using GLMSWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GLMSInfrastructure.DTOs;

namespace GLMSWeb.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ServiceRequestsApiService _api;
        private readonly ContractsApiService _contractsApi;

        public ServiceRequestsController(
            ServiceRequestsApiService api,
            ContractsApiService contractsApi)
        {
            _api = api;
            _contractsApi = contractsApi;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _api.GetServiceRequests();
            return View(requests);
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            var request = await _api.GetServiceRequest(id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        // GET: ServiceRequests/Create
        public async Task<IActionResult> Create()
        {
            var contractsList = new List<ContractDto>();

            try
            {
                var apiContracts = await _contractsApi.GetContracts();

                if (apiContracts != null && apiContracts.Any())
                {
                    contractsList.AddRange(apiContracts);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"API Data Sync Error: {ex.Message}");
            }

            // FIXED: Using ContractList to prevent the HTML binding collision
            if (contractsList.Any())
            {
                ViewBag.ContractList = new SelectList(contractsList, "Id", "Id");
            }
            else
            {
                ModelState.AddModelError("", "No active contract contracts found via the API.");
                ViewBag.ContractList = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var success = await _api.CreateServiceRequest(request);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create service request via API");

                var contracts = await _contractsApi.GetContracts();

                // FIXED: Updated here as well for model validation failure re-renders
                ViewBag.ContractList = new SelectList(
                    contracts,
                    "Id",
                    "Id"
                );

                return View(request);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var request = await _api.GetServiceRequest(id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceRequest request)
        {
            var success = await _api.UpdateServiceRequest(request);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to update service request via API");
                return View(request);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _api.GetServiceRequest(id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _
                .DeleteServiceRequest(id);
            return RedirectToAction(nameof(Index));
        }
    }
}