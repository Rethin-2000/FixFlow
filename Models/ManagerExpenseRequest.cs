namespace FixFlowApi.Models
{
    public class ManagerExpenseRequest
    {
        public int ExpenseRequestId { get; set; }
        public int RequestId { get; set; }
        public string RequestTitle { get; set; }
        public string TechnicianName { get; set; }
        public string Description { get; set; }
        public decimal EstimatedAmount { get; set; }
        public decimal? ActualAmount { get; set; }
        public string Status { get; set; }
        public string? ReviewedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}