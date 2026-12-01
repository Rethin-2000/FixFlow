namespace FixFlowMvc.Models.Employee
{
    public class AnnouncementsApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<AnnouncementViewModel> Data { get; set; }
            = new List<AnnouncementViewModel>();
    }
}