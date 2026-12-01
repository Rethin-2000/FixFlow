namespace FixFlowMvc.Models.Technician
{
    public class TechnicianExpensesApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }

        public List<TechnicianExpenseViewModel> Data { get; set; }
            = new List<TechnicianExpenseViewModel>();
    }
}