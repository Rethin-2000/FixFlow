namespace FixFlowApi.DTOs
{
    public class UpdateAnnouncementDTO
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}