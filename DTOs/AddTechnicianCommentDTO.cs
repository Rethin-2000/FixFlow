using System.ComponentModel.DataAnnotations;

namespace FixFlowApi.DTOs
{
    public class AddTechnicianCommentDTO
    {
        [Required]
        [StringLength(2000)]
        public string CommentText { get; set; }

        [Required]
        public string Visibility { get; set; }
    }
}