namespace FixFlowMvc.Models.Technician
{
    public class TechnicianDashboardViewModel
    {
        public int TotalAssignedRequests { get; set; }
        public int PendingRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int ResolvedRequests { get; set; }
        public int TotalExpenses { get; set; }
    }
}