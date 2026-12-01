
using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models.Manager
{
    public class AssignTechnicianViewModel
    {
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Please select a technician.")]
        public int? TechnicianId { get; set; }
    }
}
