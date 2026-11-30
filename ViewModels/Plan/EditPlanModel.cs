
using System.ComponentModel.DataAnnotations;

namespace gym.ViewModels.Plan
{
    public class EditPlanModel
    {
        [Display(Name = "Price(EGP)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 365,
            ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }
    }
}
