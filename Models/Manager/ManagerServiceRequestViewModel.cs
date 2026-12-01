
namespace FixFlowMvc.Models.Manager
{
    public class ManagerServiceRequestViewModel
    {
        public int RequestId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string RequesterName { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public string? TechnicianName { get; set; }

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
