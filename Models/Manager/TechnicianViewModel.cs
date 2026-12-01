
namespace FixFlowMvc.Models.Manager
{
    public class TechnicianViewModel
    {
        public int UserId { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string? DepartmentName { get; set; }
    }
}
