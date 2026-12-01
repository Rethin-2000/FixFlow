namespace FixFlowMvc.Models.Technician
{
    public class TechnicianAssignedRequestsApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }

        public List<TechnicianAssignedRequestViewModel> Data
        { get; set; } = new List<TechnicianAssignedRequestViewModel>();
    }
}