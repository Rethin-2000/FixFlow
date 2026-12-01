
namespace FixFlowMvc.Models.Employee
{
    public class EmployeeDashboardViewModel
    {
        public int TotalRequests { get; set; }

        public int SubmittedRequests { get; set; }

        public int InProgressRequests { get; set; }

        public int ResolvedRequests { get; set; }
        public int AssignedRequests { get; set; }
        public int RejectedRequests { get; set; }

        public List<EmployeeRequestViewModel> RecentRequests { get; set; }
            = new List<EmployeeRequestViewModel>();
    }

    public class EmployeeRequestViewModel
    {
        public int RequestId { get; set; }

        public string Title { get; set; }

        public string CategoryName { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
