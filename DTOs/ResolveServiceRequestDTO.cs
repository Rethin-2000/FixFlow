using System.ComponentModel.DataAnnotations;

namespace FixFlowApi.DTOs
{
    public class ResolveServiceRequestDTO
    {
        [Required]
        [StringLength(2000)]
        public string ResolutionSummary { get; set; }
    }
}