namespace FixFlowMvc.Models.Technician
{
    public class TechnicianRequestCommentViewModel
    {
        public int CommentId { get; set; }
        public int RequestId { get; set; }
        public int UserId { get; set; }
        public string CommentedBy { get; set; }
        public string CommenterRole { get; set; }
        public string CommentText { get; set; }
        public string Visibility { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}