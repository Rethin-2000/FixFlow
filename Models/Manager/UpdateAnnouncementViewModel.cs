using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Manager
{
    public class UpdateAnnouncementViewModel
    {
        public int AnnouncementId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required.")]
        public string Message { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }
    }
}