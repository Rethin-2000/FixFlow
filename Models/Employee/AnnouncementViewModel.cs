namespace FixFlowMvc.Models.Employee
{
    public class AnnouncementViewModel
    {
        public int AnnouncementId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}