using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels
{
    public class EditPlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is Required !")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description Must be contain atleast 5 character")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Duration is Required !")]
        [Range(1, 365, ErrorMessage = "DurationDay Must be between 1 And 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationDay { get; set; }

        [Required(ErrorMessage = "Price is Required !")]
        [Range(0.01, 10000, ErrorMessage = "Price Must be greater than 0")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

    }
}
