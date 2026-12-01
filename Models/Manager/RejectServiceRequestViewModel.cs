using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Manager
{
    public class RejectServiceRequestViewModel
    {
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Please provide a rejection reason.")]
        public string RejectionReason { get; set; } = string.Empty;
    }
}