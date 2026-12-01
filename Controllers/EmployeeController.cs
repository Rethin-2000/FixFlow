using FixFlowMvc.Helpers;
using FixFlowMvc.Models;
using FixFlowMvc.Models.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace FixFlowMvc.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApiClientHelper _apiClientHelper;

        public EmployeeController(ApiClientHelper apiClientHelper)
        {
            _apiClientHelper = apiClientHelper;
        }

        public async Task<IActionResult> Dashboard()
        {
            var client = await _apiClientHelper
                .GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                "api/ServiceRequest/my-requests");

            if (!response.IsSuccessStatusCode)
            {
                return Content(
                    $"Unable to retrieve requests. Status: {response.StatusCode}");
            }

            var apiResult = await response.Content
                .ReadFromJsonAsync<EmployeeRequestsApiResponse>();

            var requests = apiResult?.Data
                ?? new List<EmployeeRequestViewModel>();

            var model = new EmployeeDashboardViewModel
            {
                TotalRequests = requests.Count,

                SubmittedRequests = requests.Count(
                    r => r.Status == "Submitted"),

                InProgressRequests = requests.Count(
                    r => r.Status == "InProgress"),

                ResolvedRequests = requests.Count(
                    r => r.Status == "Resolved"),
                AssignedRequests = requests.Count(r => r.Status == "Assigned"),
                RejectedRequests = requests.Count(r => r.Status == "Rejected"),

                RecentRequests = requests
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }


        public async Task<IActionResult> MyRequests(string? status,string? search,string? sortOrder = "newest",int page=1)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var apiUrl = "api/ServiceRequest/my-requests";

            if (!string.IsNullOrWhiteSpace(status))
            {
                apiUrl += $"?status={Uri.EscapeDataString(status)}";
            }

            var response = await client.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                return Content($"Unable to retrieve requests. Status: {response.StatusCode}");
            }

            var apiResult = await response.Content
                .ReadFromJsonAsync<EmployeeRequestsApiResponse>();

            var requests = apiResult?.Data
                ?? new List<EmployeeRequestViewModel>();

            // Filter requests by title
            if (!string.IsNullOrWhiteSpace(search))
            {
                requests = requests
                    .Where(r => r.Title.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Sort requests by creation date
            requests = sortOrder == "oldest"
                ? requests.OrderBy(r => r.CreatedAt).ToList()
                : requests.OrderByDescending(r => r.CreatedAt).ToList();

            int pageSize = 5;

            int totalRequests = requests.Count;

            var pagedRequests = requests
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(
                totalRequests / (double)pageSize);

            ViewBag.TotalRequests = totalRequests;

            var model = pagedRequests.Select(r => new MyRequestsViewModel
            {
                RequestId = r.RequestId,
                Title = r.Title,
                CategoryName = r.CategoryName,
                Priority = r.Priority,
                Status = r.Status,
                CreatedAt = r.CreatedAt
            }).ToList();

           
            ViewBag.SelectedStatus = status;
            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateRequest()
        {
            await LoadCategoriesAsync();
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(CreateServiceRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var requestData = new
            {
                model.Title,
                model.Description,
                CategoryId = model.CategoryId!.Value
            };

            var response = await client.PostAsJsonAsync(
                "api/ServiceRequest/Create", requestData);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to create service request.");

                await LoadCategoriesAsync();
                return View(model);
            }

            TempData["SuccessMessage"] =
                "Service request created successfully!";

            return RedirectToAction("MyRequests");
        }

        private async Task LoadCategoriesAsync()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                "api/ServiceRequest/categories");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Categories = new List<RequestCategoryViewModel>();
                return;
            }

            var result = await response.Content
                .ReadFromJsonAsync<EmployeeCategoriesApiResponse>();

            ViewBag.Categories = result?.Data
                ?? new List<RequestCategoryViewModel>();
        }

        [HttpGet]
        public async Task<IActionResult> RequestDetails(int requestId)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            // Get service request details
            var response = await client.GetAsync(
                $"api/ServiceRequest/request-details/{requestId}");

            if (!response.IsSuccessStatusCode)
            {
                return Content(
                    $"Unable to retrieve request details. Status: {response.StatusCode}");
            }

            var apiResult = await response.Content
                .ReadFromJsonAsync<RequestDetailsApiResponse>();

            if (apiResult == null || !apiResult.Success || apiResult.Data == null)
            {
                return NotFound("Request details not found.");
            }

            var model = apiResult.Data;

            // Get request comments
            var commentsResponse = await client.GetAsync(
                $"api/ServiceRequest/{requestId}/comments");

            if (commentsResponse.IsSuccessStatusCode)
            {
                var commentsResult = await commentsResponse.Content
                    .ReadFromJsonAsync<RequestCommentsApiResponse>();

                model.Comments = commentsResult?.Data
                    ?? new List<RequestCommentViewModel>();
            }

            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> RequestComments(int requestId)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                $"api/ServiceRequest/{requestId}/comments");

            if (!response.IsSuccessStatusCode)
            {
                return Content(
                    $"Unable to retrieve comments. Status: {response.StatusCode}");
            }

            var apiResult = await response.Content
                .ReadFromJsonAsync<RequestCommentsApiResponse>();

            var comments = apiResult?.Data
                ?? new List<RequestCommentViewModel>();

            return Json(comments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(
    int requestId,
    AddRequestCommentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(
                    "RequestDetails",
                    new { requestId });
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var requestData = new
            {
                CommentText = model.CommentText
            };

            var response = await client.PostAsJsonAsync(
                $"api/ServiceRequest/{requestId}/comments",
                requestData);

            if (!response.IsSuccessStatusCode)
            {
                return Content(
                    $"Unable to add comment. Status: {response.StatusCode}");
            }

            TempData["CommentSuccess"] = "Comment added successfully!";

            return RedirectToAction(
                "RequestDetails",
                new { requestId });
        }

        [HttpGet]
        public async Task<IActionResult> Announcements()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync(
                "api/ServiceRequest/announcements");

            if (!response.IsSuccessStatusCode)
            {
                return Content(
                    $"Unable to retrieve announcements. Status: {response.StatusCode}");
            }

            var apiResult = await response.Content
                .ReadFromJsonAsync<AnnouncementsApiResponse>();

            var announcements = apiResult?.Data
                ?? new List<AnnouncementViewModel>();

            return View(announcements);
        }
    }
}
