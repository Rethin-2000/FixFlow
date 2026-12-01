using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Technician
{
    public class CreateExpenseRequestViewModel
    {
        [Required]
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 1000000,
            ErrorMessage = "Estimated amount must be greater than zero.")]
        public decimal EstimatedAmount { get; set; }
    }
}