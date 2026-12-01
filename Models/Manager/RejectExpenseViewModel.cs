using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Manager
{
    public class RejectExpenseViewModel
    {
        public int ExpenseRequestId { get; set; }

        [Required(ErrorMessage = "Rejection reason is required.")]
        [StringLength(1000, ErrorMessage = "Rejection reason cannot exceed 1000 characters.")]
        public string RejectionReason { get; set; } = string.Empty;
    }
}