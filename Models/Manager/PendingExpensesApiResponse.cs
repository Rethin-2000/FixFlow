namespace FixFlowMvc.Models.Manager
{
    public class PendingExpensesApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }
        public List<PendingExpenseViewModel> Data { get; set; } = new();
    }
}