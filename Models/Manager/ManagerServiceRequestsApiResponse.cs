
namespace FixFlowMvc.Models.Manager
{
    public class ManagerServiceRequestsApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<ManagerServiceRequestViewModel> Data { get; set; }
            = new List<ManagerServiceRequestViewModel>();
    }
}
