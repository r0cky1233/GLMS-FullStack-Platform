using Microsoft.AspNetCore.Mvc;
using ST10448759PROG3AP2.Models;
using ST10448759PROG3AP2.Services;

namespace ST10448759PROG3AP2.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly IApiService _apiService;

        public ServiceRequestsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _apiService.GetServiceRequestsAsync();
            return View(requests);
        }

        public async Task<IActionResult> Details(int id)
        {
            var request = await _apiService.GetServiceRequestByIdAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Contracts = await _apiService.GetContractsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Contracts = await _apiService.GetContractsAsync();
                return View(request);
            }

            var (success, message) = await _apiService.CreateServiceRequestAsync(request);
            if (!success)
            {
                // This surfaces the business rule error from the API (e.g. expired contract)
                ModelState.AddModelError(string.Empty, $"Workflow Error: {message}");
                ViewBag.Contracts = await _apiService.GetContractsAsync();
                return View(request);
            }

            TempData["Success"] = "Service request created successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
