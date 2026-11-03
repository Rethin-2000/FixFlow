namespace FixFlowApi.DTOs
{
    public class CreateServiceRequestDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
    }
}
