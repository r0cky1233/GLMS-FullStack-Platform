using Microsoft.AspNetCore.Mvc;
using ST10448759PROG3AP2.Models;
using ST10448759PROG3AP2.Services;

namespace ST10448759PROG3AP2.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IApiService _apiService;

        public ClientsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _apiService.GetClientsAsync();
            return View(clients);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            var result = await _apiService.CreateClientAsync(client);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create client. Please try again.");
                return View(client);
            }

            TempData["Success"] = "Client created successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
