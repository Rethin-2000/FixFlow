
namespace FixFlowMvc.Models.Manager
{
    public class TechniciansApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<TechnicianViewModel> Data { get; set; }
            = new List<TechnicianViewModel>();
    }
}
