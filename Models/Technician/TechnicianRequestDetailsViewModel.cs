namespace FixFlowMvc.Models.Technician
{
    public class TechnicianRequestDetailsViewModel
    {
        public int RequestId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public string RequesterName { get; set; }
        public string? DepartmentName { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AssignedAt { get; set; }
        public string? ResolutionSummary { get; set; }
    }
}