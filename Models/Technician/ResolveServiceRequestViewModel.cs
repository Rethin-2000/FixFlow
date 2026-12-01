using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Technician
{
    public class ResolveServiceRequestViewModel
    {
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Resolution summary is required.")]
        [StringLength(1000, ErrorMessage = "Resolution summary cannot exceed 1000 characters.")]
        public string ResolutionSummary { get; set; }
    }
}