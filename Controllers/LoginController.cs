
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net.Http.Json;
using System.Security.Claims;
using FixFlowMvc.Models;

namespace FixFlowMvc.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("FixFlowApi");

            var response = await client.PostAsJsonAsync("api/Login", new
            {
                employeeId = model.EmployeeId,
                password = model.Password
            });

            var responseText = await response.Content.ReadAsStringAsync();

            Console.WriteLine("API Status: " + response.StatusCode);
            Console.WriteLine("API Response: " + responseText);

            LoginApiResponse? result = null;

            try
            {
                result = System.Text.Json.JsonSerializer.Deserialize<LoginApiResponse>(
                    responseText,
                    new System.Text.Json.JsonSerializerOptions(
                        System.Text.Json.JsonSerializerDefaults.Web
                    )
                );
            }
            catch (System.Text.Json.JsonException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Authentication API returned an invalid response. Please check the API."
                );

                return View(model);
            }

            if (!response.IsSuccessStatusCode ||
                result == null ||
                !result.Success ||
                string.IsNullOrWhiteSpace(result.Token))
            {
                ModelState.AddModelError(
                    string.Empty,
                    result?.Message ?? "Unable to connect to authentication service.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, result.UserId.ToString()),
                new Claim(ClaimTypes.Name, result.FullName),
                new Claim(ClaimTypes.Role, result.Role),
                new Claim("EmployeeId", result.EmployeeId),
                new Claim("FirstLogin", result.FirstLogin.ToString())
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
            };

            properties.StoreTokens(new[]
            {
                new AuthenticationToken
                {
                    Name = "access_token",
                    Value = result.Token
                }
            });

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties);

            switch (result.Role)
            {
                case "Employee":
                    return RedirectToAction("Dashboard", "Employee");

                case "Technician":
                    return RedirectToAction("Dashboard", "Technician");

                case "Manager":
                    return RedirectToAction("Dashboard", "Manager");

                default:
                    await HttpContext.SignOutAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Login");
        }
    }
}
