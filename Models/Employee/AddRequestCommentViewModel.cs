using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Employee
{
    public class AddRequestCommentViewModel
    {
        [Required(ErrorMessage = "Comment cannot be empty.")]
        [StringLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters.")]
        public string CommentText { get; set; }
    }
}