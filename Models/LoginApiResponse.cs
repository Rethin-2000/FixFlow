
namespace FixFlowMvc.Models
{
    public class LoginApiResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public int UserId { get; set; }

        public string EmployeeId { get; set; }

        public string FullName { get; set; }

        public string Role { get; set; }

        public bool FirstLogin { get; set; }
        public string Token { get; set; }
    }
}
