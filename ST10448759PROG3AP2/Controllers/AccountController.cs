using Microsoft.AspNetCore.Mvc;
using ST10448759PROG3AP2.Services;

namespace ST10448759PROG3AP2.Controllers
{
    public class AccountController : Controller
    {
        private readonly IApiService _apiService;

        public AccountController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, skip the login page
            if (HttpContext.Session.GetString("JwtToken") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var token = await _apiService.LoginAsync(username, password);

            if (token == null)
            {
                ViewBag.Error = "Invalid username or password. Please try again.";
                return View();
            }

            HttpContext.Session.SetString("JwtToken", token);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
