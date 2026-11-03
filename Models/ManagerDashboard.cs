namespace FixFlowApi.Models
{
    public class ManagerDashboard
    {
        public int TotalRequests { get; set; }

        public int PendingAssignment { get; set; }

        public int InProgressRequests { get; set; }

        public int ResolvedRequests { get; set; }

        public int RejectedRequests { get; set; }

        public int TotalTechnicians { get; set; }

        public int PendingExpenseApprovals { get; set; }
    }
}