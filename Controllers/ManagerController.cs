
using FixFlowMvc.Helpers;
using FixFlowMvc.Models.Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace FixFlowMvc.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly ApiClientHelper _apiClientHelper;

        public ManagerController(ApiClientHelper apiClientHelper)
        {
            _apiClientHelper = apiClientHelper;
        }


        public async Task<IActionResult> Dashboard()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync("api/Manager/Dashboard");

            if (!response.IsSuccessStatusCode)
            {
                return View(new ManagerDashboardViewModel());
            }

            var result = await response.Content.ReadFromJsonAsync<ManagerDashboardApiResponse>();

            var dashboard = result?.Data ?? new ManagerDashboardViewModel();

            return View(dashboard);
        }


        public async Task<IActionResult> ServiceRequests(
            string? status,
            string? priority,
            string? dateFilter,
            string? search)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(status))
                query.Add($"status={Uri.EscapeDataString(status)}");

            if (!string.IsNullOrWhiteSpace(priority))
                query.Add($"priority={Uri.EscapeDataString(priority)}");

            if (!string.IsNullOrWhiteSpace(dateFilter))
                query.Add($"dateFilter={Uri.EscapeDataString(dateFilter)}");

            if (!string.IsNullOrWhiteSpace(search))
                query.Add($"search={Uri.EscapeDataString(search)}");

            string url = "api/Manager/ServiceRequests";

            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<ManagerServiceRequestViewModel>());
            }

            var result = await response.Content
                .ReadFromJsonAsync<ManagerServiceRequestsApiResponse>();

            var requests = result?.Data
                ?? new List<ManagerServiceRequestViewModel>();


            var techniciansResponse = await client.GetAsync("api/Manager/Technicians");

            var techniciansResult = await techniciansResponse.Content
                .ReadFromJsonAsync<TechniciansApiResponse>();

            ViewBag.Technicians = techniciansResult?.Data
                ?? new List<TechnicianViewModel>();


            return View(requests);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTechnician(
            AssignTechnicianViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please select a technician.";
                return RedirectToAction("ServiceRequests");
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var request = new
            {
                TechnicianId = model.TechnicianId
            };

            var response = await client.PutAsJsonAsync(
                $"api/Manager/ServiceRequests/{model.RequestId}/AssignTechnician",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Technician assigned successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to assign technician.";
            }

            return RedirectToAction("ServiceRequests");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePriority(
            UpdateRequestPriorityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please select a valid priority.";
                return RedirectToAction("ServiceRequests");
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var request = new
            {
                Priority = model.Priority
            };

            var response = await client.PutAsJsonAsync(
                $"api/Manager/ServiceRequests/{model.RequestId}/priority",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Request priority updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update request priority.";
            }

            return RedirectToAction("ServiceRequests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectServiceRequest(
    RejectServiceRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide a rejection reason.";
                return RedirectToAction("ServiceRequests");
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var request = new
            {
                RejectionReason = model.RejectionReason
            };

            var response = await client.PutAsJsonAsync(
                $"api/Manager/ServiceRequests/{model.RequestId}/reject",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Service request rejected successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to reject service request.";
            }

            return RedirectToAction("ServiceRequests");
        }

        public async Task<IActionResult> ExpenseApprovals()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync("api/Manager/expenses/pending");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<PendingExpenseViewModel>());
            }

            var result = await response.Content
                .ReadFromJsonAsync<PendingExpensesApiResponse>();

            var expenses = result?.Data ?? new List<PendingExpenseViewModel>();

            return View(expenses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveExpense(
    ApproveExpenseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid approval notes.";
                return RedirectToAction("ExpenseApprovals");
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var request = new
            {
                ApprovalNotes = model.ApprovalNotes
            };

            var response = await client.PutAsJsonAsync(
                $"api/Manager/expenses/{model.ExpenseRequestId}/approve",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Expense approved successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to approve expense.";
            }

            return RedirectToAction("ExpenseApprovals");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectExpense(
    RejectExpenseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide a valid rejection reason.";
                return RedirectToAction("ExpenseApprovals");
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var request = new
            {
                RejectionReason = model.RejectionReason
            };

            var response = await client.PutAsJsonAsync(
                $"api/Manager/expenses/{model.ExpenseRequestId}/reject",
                request);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Expense rejected successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to reject expense.";
            }

            return RedirectToAction("ExpenseApprovals");
        }

        public async Task<IActionResult> AllExpenses()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync("api/Manager/expenses");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<ManagerExpenseViewModel>());
            }

            var result = await response.Content
                .ReadFromJsonAsync<ManagerExpensesApiResponse>();

            var expenses = result?.Data ?? new List<ManagerExpenseViewModel>();

            return View(expenses);
        }

        public async Task<IActionResult> Announcements()
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetAsync("api/Manager/announcements");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<ManagerAnnouncementViewModel>());
            }

            var result = await response.Content
                .ReadFromJsonAsync<ManagerAnnouncementsApiResponse>();

            var announcements = result?.Data
                ?? new List<ManagerAnnouncementViewModel>();

            return View(announcements);
        }

        [HttpGet]
        public IActionResult CreateAnnouncement()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAnnouncement(
    CreateAnnouncementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.PostAsJsonAsync(
                "api/Manager/announcements",
                model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Announcement created successfully.";
                return RedirectToAction("Announcements");
            }

            ModelState.AddModelError(
                string.Empty,
                "Failed to create announcement.");

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditAnnouncement(int id)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.GetFromJsonAsync<ManagerAnnouncementsApiResponse>(
                "api/Manager/announcements");

            var announcement = response?.Data?
                .FirstOrDefault(a => a.AnnouncementId == id);

            if (announcement == null)
            {
                return NotFound();
            }

            var model = new UpdateAnnouncementViewModel
            {
                AnnouncementId = announcement.AnnouncementId,
                Title = announcement.Title,
                Message = announcement.Message,
                ExpiryDate = announcement.ExpiryDate
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAnnouncement(
    UpdateAnnouncementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.PutAsJsonAsync(
                $"api/Manager/announcements/{model.AnnouncementId}",
                new
                {
                    model.Title,
                    model.Message,
                    model.ExpiryDate
                });

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] =
                    "Announcement updated successfully.";

                return RedirectToAction("Announcements");
            }

            ModelState.AddModelError(
                string.Empty,
                "Failed to update announcement.");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            var client = await _apiClientHelper.GetAuthenticatedClientAsync();

            var response = await client.DeleteAsync(
                $"api/Manager/announcements/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] =
                    "Announcement deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Failed to delete announcement.";
            }

            return RedirectToAction("Announcements");
        }
    }
}
