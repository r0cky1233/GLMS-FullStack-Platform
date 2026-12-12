using Microsoft.AspNetCore.Mvc;
using ST10448759PROG3AP2.Models;
using ST10448759PROG3AP2.Services;

namespace ST10448759PROG3AP2.Controllers
{
    public class ContractsController : Controller
    {
        private readonly IApiService _apiService;

        public ContractsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index(string? statusFilter)
        {
            var contracts = await _apiService.GetContractsAsync(statusFilter);
            ViewBag.CurrentFilter = statusFilter;
            return View(contracts);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Clients = await _apiService.GetClientsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Clients = await _apiService.GetClientsAsync();
                return View(contract);
            }

            var result = await _apiService.CreateContractAsync(contract);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create contract. Please try again.");
                ViewBag.Clients = await _apiService.GetClientsAsync();
                return View(contract);
            }

            TempData["Success"] = "Contract created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _apiService.UpdateContractStatusAsync(id, status);
            TempData["Success"] = $"Contract status updated to {status}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
