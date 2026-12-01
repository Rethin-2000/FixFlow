namespace FixFlowMvc.Models.Employee
{
    public class RequestDetailsViewModel
    {
        public int RequestId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string CategoryName { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? AssignedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public string? ResolutionSummary { get; set; }

        public string? TechnicianName { get; set; }
        public List<RequestCommentViewModel> Comments { get; set; }
    = new List<RequestCommentViewModel>();
    }
}