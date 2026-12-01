namespace FixFlowMvc.Models.Technician
{
    public class TechnicianCommentsApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }

        public List<TechnicianRequestCommentViewModel> Data { get; set; }
            = new List<TechnicianRequestCommentViewModel>();
    }
}