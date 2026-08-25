using System.ComponentModel.DataAnnotations;

namespace FitLog.Models.ViewModels
{
    public class ProfileSetupViewModel
    {
        [Required(ErrorMessage = "Weight is required")]
        [Range(30, 250, ErrorMessage = "Weight must be between 30 and 250 kg")]
        [Display(Name = "Weight (kg)")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Height is required")]
        [Range(100, 250, ErrorMessage = "Height must be between 100 and 250 cm")]
        [Display(Name = "Height (cm)")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Please select a fitness goal")]
        [Display(Name = "Fitness Goal")]
        public FitnessGoal Goal { get; set; }
    }
}
