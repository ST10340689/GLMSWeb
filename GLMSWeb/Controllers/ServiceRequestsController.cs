using GLMSInfrastructure.Models;
using GLMSWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMSWeb.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ServiceRequestsApiService _api;

        public ServiceRequestsController(ServiceRequestsApiService api)
        {
            _api = api;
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

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var success = await _api.CreateServiceRequest(request);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create service request via API");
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
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _api.DeleteServiceRequest(id);
            return RedirectToAction(nameof(Index));
        }
    }
}