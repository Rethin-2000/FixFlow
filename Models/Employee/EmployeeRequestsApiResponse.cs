using FixFlowMvc.Models.Employee;

namespace FixFlowMvc.Models
{
    public class EmployeeRequestsApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }

        public List<EmployeeRequestViewModel> Data { get; set; }
            = new List<EmployeeRequestViewModel>();
    }
}