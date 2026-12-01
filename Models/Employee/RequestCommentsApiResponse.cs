namespace FixFlowMvc.Models.Employee
{
    public class RequestCommentsApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<RequestCommentViewModel> Data { get; set; }
            = new List<RequestCommentViewModel>();
    }
}