namespace FixFlowMvc.Models.Manager
{
    public class ManagerAnnouncementsApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }

        public List<ManagerAnnouncementViewModel> Data { get; set; } = new();
    }
}