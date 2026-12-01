namespace FixFlowMvc.Models.Employee
{
    public class RequestCommentViewModel
    {
        public int CommentId { get; set; }

        public int RequestId { get; set; }

        public int UserId { get; set; }

        public string CommentedBy { get; set; }

        public string CommenterRole { get; set; }

        public string CommentText { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}