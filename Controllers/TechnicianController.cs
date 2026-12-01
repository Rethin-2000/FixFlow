using FixFlowMvc.Helpers;
using FixFlowMvc.Models.Technician;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixFlowMvc.Controllers
{
    [Authorize(Roles = "Technician")]
    public class TechnicianController : Controller
    {
        private readonly ApiClientHelper _apiClientHelper;

        public TechnicianController(ApiClientHelper apiClientHelper)
        {
            _apiClientHelper = apiClientHelper;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetFromJsonAsync<TechnicianAssignedRequestsApiResponse>(
                "api/Technician/assigned-requests");

            var requests = response?.Data
                ?? new List<TechnicianAssignedRequestViewModel>();

            var model = new TechnicianDashboardViewModel
            {
                TotalAssignedRequests = requests.Count,
                PendingRequests = requests.Count(r => r.Status == "Assigned"),
                InProgressRequests = requests.Count(r => r.Status == "InProgress"),
                ResolvedRequests = requests.Count(r => r.Status == "Resolved")
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AssignedRequests()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetFromJsonAsync<TechnicianAssignedRequestsApiResponse>(
                "api/Technician/assigned-requests");

            var requests = response?.Data
                ?? new List<TechnicianAssignedRequestViewModel>();

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> RequestDetails(int id)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetFromJsonAsync<TechnicianRequestDetailsApiResponse>(
                $"api/Technician/requests/{id}");

            if (response == null || !response.Success || response.Data == null)
            {
                return NotFound();
            }

            return View(response.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartRequest(int requestId)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.PutAsync(
                $"api/Technician/requests/{requestId}/start",
                null
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Request started successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();

                TempData["ErrorMessage"] = error;
            }

            return RedirectToAction("RequestDetails", new { id = requestId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveRequest(
    ResolveServiceRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(
                    "RequestDetails",
                    new { id = model.RequestId }
                );
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.PutAsJsonAsync(
                $"api/Technician/requests/{model.RequestId}/resolve",
                new
                {
                    resolutionSummary = model.ResolutionSummary
                }
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Request resolved successfully.";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = error;
            }

            return RedirectToAction(
                "RequestDetails",
                new { id = model.RequestId }
            );
        }

        [HttpGet]
        public async Task<IActionResult> MyExpenses()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync("api/Technician/expenses");

            var expenses = new List<TechnicianExpenseViewModel>();

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<TechnicianExpensesApiResponse>();

                expenses = result?.Data ?? new List<TechnicianExpenseViewModel>();
            }

            return View(expenses);
        }

        [HttpGet]
        public async Task<IActionResult> CreateExpense()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetFromJsonAsync<TechnicianAssignedRequestsApiResponse>(
                "api/Technician/assigned-requests");

            ViewBag.AssignedRequests = response?.Data
                ?? new List<TechnicianAssignedRequestViewModel>();

            return View(new CreateExpenseRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExpense(CreateExpenseRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var client = await _apiClientHelper.GetAuthenticatedClientAsync();

                var requests = await client.GetFromJsonAsync<TechnicianAssignedRequestsApiResponse>(
                    "api/Technician/assigned-requests");

                ViewBag.AssignedRequests = requests?.Data
                    ?? new List<TechnicianAssignedRequestViewModel>();

                return View(model);
            }

            var apiClient = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await apiClient.PostAsJsonAsync(
                "api/Technician/expenses",
                model
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Expense request submitted successfully.";
                return RedirectToAction("MyExpenses");
            }

            TempData["ErrorMessage"] =
                await response.Content.ReadAsStringAsync();

            return RedirectToAction("MyExpenses");
        }

        [HttpGet]
        public async Task<IActionResult> RequestComments(int requestId)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                $"api/Technician/requests/{requestId}/comments");

            var comments = new List<TechnicianRequestCommentViewModel>();

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<TechnicianCommentsApiResponse>();

                comments = result?.Data
                    ?? new List<TechnicianRequestCommentViewModel>();
            }

            ViewBag.RequestId = requestId;

            return View(comments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(
    AddTechnicianCommentViewModel model)
        {
            Console.WriteLine("AddComment action called!");
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please enter a valid comment.";
                return RedirectToAction(
                    "RequestComments",
                    new { requestId = model.RequestId }
                );
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.PostAsJsonAsync(
                $"api/Technician/requests/{model.RequestId}/comments",
                new
                {
                    commentText = model.CommentText,
                    visibility = model.Visibility
                }
            );

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Comment added successfully.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    await response.Content.ReadAsStringAsync();
            }

            return RedirectToAction(
                "RequestComments",
                new { requestId = model.RequestId }
            );
        }

        [HttpGet]
        public async Task<IActionResult> Announcements()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                "api/ServiceRequest/announcements");

            var announcements = new List<TechnicianAnnouncementViewModel>();

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content
                    .ReadFromJsonAsync<TechnicianAnnouncementsApiResponse>();

                announcements = result?.Data
                    ?? new List<TechnicianAnnouncementViewModel>();
            }

            return View(announcements);
        }

    }


}