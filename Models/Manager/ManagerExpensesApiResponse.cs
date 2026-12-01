namespace FixFlowMvc.Models.Manager
{
    public class ManagerExpensesApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }

        public List<ManagerExpenseViewModel> Data { get; set; } = new();
    }
}