using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Technician
{
    public class AddTechnicianCommentViewModel
    {
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Comment is required.")]
        [StringLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters.")]
        public string CommentText { get; set; }

        [Required(ErrorMessage = "Please select visibility.")]
        public string Visibility { get; set; }
    }
}