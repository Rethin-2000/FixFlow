namespace FixFlowApi.Models
{
    public class ManagerAnnouncement
    {
        public int AnnouncementId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string CreatedBy { get; set; }
    }
}