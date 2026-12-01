namespace FixFlowMvc.Models.Manager
{
    public class ManagerExpenseViewModel
    {
        public int ExpenseRequestId { get; set; }
        public int RequestId { get; set; }
        public string RequestTitle { get; set; } = string.Empty;
        public string TechnicianName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal EstimatedAmount { get; set; }
        public decimal? ActualAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ReviewedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}