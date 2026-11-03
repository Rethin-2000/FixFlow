namespace FixFlowApi.Models
{
    public class LoginUser
    {
        public int UserId { get; set; }
        public string EmployeeId { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public bool FirstLogin { get; set; }

       
    }
}
