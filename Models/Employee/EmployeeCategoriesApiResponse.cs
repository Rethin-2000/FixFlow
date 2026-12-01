namespace FixFlowMvc.Models.Employee
{
    public class EmployeeCategoriesApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<RequestCategoryViewModel> Data { get; set; }
            = new List<RequestCategoryViewModel>();
    }
}
