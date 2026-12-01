
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FixFlowMvc.Helpers;

namespace FixFlowMvc.Controllers
{
    [Authorize(Roles = "Employee")]
    public class TestApiController : Controller
    {
        private readonly ApiClientHelper _apiClientHelper;

        public TestApiController(ApiClientHelper apiClientHelper)
        {
            _apiClientHelper = apiClientHelper;
        }

        public async Task<IActionResult> Index()
        {
            var client = await _apiClientHelper
                .GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                "api/ServiceRequest/my-requests");

            var result = await response.Content.ReadAsStringAsync();

            return Content(
                $"API Status: {response.StatusCode}\n\n{result}");
        }
    }
}
