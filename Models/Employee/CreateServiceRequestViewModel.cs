using System.ComponentModel.DataAnnotations;

namespace FixFlowMvc.Models
{
    public class CreateServiceRequestViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

       
    }
}