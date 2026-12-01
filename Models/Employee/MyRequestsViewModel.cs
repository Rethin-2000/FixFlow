namespace FixFlowMvc.Models.Employee
{
    public class MyRequestsViewModel
    {
        public int RequestId { get; set; }
        public string Title { get; set; }
        public string CategoryName { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}