using GLMSInfrastructure.Models;
using GLMSWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMSWeb.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ClientsApiService _api;

        public ClientsController(ClientsApiService api)
        {
            _api = api;
        }

        // GET: Clients
        public async Task<IActionResult> Index()
        {
            var clients = await _api.GetClients();
            return View(clients);
        }

        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = await _api.GetClient(id);

            if (client == null)
                return NotFound();

            return View(client);
        }

        // GET: Clients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            var success = await _api.CreateClient(client);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to create client via API");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _api.GetClient(id);

            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(client);

            var success = await _api.UpdateClient(client);

            if (!success)
            {
                ModelState.AddModelError("", "Failed to update client via API");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _api.GetClient(id);

            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _api.DeleteClient(id);

            if (!success)
                return BadRequest("Failed to delete client");

            return RedirectToAction(nameof(Index));
        }
    }
}