using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitLog.Models
{
    public class DailyLog
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;

       
        [Required]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        // Foreign Key للصنف
        [Required]
        public int FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem FoodItem { get; set; }

        [Required]
        public double QuantityInGrams { get; set; }

        



        [NotMapped]
        public double TotalCalories => FoodItem != null ? (FoodItem.Calories / 100) * QuantityInGrams : 0;

        [NotMapped]
        public double TotalProtein => FoodItem != null ? (FoodItem.Protein / 100) * QuantityInGrams : 0;

        [NotMapped]
        public double TotalCarbs => FoodItem != null ? (FoodItem.Carbs / 100) * QuantityInGrams : 0;

        [NotMapped]
        public double TotalFats => FoodItem != null ? (FoodItem.Fats / 100) * QuantityInGrams : 0;
    }
}
