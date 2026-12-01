using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Manager
{
    public class ApproveExpenseViewModel
    {
        public int ExpenseRequestId { get; set; }

        [StringLength(1000, ErrorMessage = "Approval notes cannot exceed 1000 characters.")]
        public string? ApprovalNotes { get; set; }
    }
}