namespace FixFlowMvc.Models.Manager
{
    public class PendingExpenseViewModel
    {
        public int ExpenseRequestId { get; set; }
        public int RequestId { get; set; }
        public string RequestTitle { get; set; } = string.Empty;
        public string TechnicianName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal EstimatedAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}