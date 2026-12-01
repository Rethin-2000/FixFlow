namespace FixFlowMvc.Models.Technician
{
    public class TechnicianAnnouncementViewModel
    {
        public int AnnouncementId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string CreatedBy { get; set; }
    }

    public class TechnicianAnnouncementsApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }
        public List<TechnicianAnnouncementViewModel> Data { get; set; }
    }
}