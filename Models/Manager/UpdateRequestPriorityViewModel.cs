
using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Manager
{
    public class UpdateRequestPriorityViewModel
    {
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Please select a priority.")]
        public string Priority { get; set; } = string.Empty;
    }
}
