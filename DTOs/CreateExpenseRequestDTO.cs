using System.ComponentModel.DataAnnotations;

namespace FixFlowApi.DTOs
{
    public class CreateExpenseRequestDTO
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 9999999999)]
        public decimal EstimatedAmount { get; set; }
    }
}