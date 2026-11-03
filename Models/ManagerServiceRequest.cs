namespace FixFlowApi.Models
{
    public class ManagerServiceRequest
    {
        public int RequestId { get; set; }

        public string Title { get; set; }

        public string CategoryName { get; set; }

        public string RequesterName { get; set; }

        public string DepartmentName { get; set; }

        public string? TechnicianName { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}