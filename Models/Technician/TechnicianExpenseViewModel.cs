namespace FixFlowMvc.Models.Technician
{
    public class TechnicianExpenseViewModel
    {
        public int ExpenseRequestId { get; set; }
        public int RequestId { get; set; }
        public string RequestTitle { get; set; }
        public string Description { get; set; }
        public decimal EstimatedAmount { get; set; }
        public decimal? ActualAmount { get; set; }
        public string Status { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}