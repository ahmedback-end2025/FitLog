using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitLog.Models
{
    public class FoodContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<DailyLog> DailyLogs { get; set; }


        public FoodContext(DbContextOptions<FoodContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            
            base.OnModelCreating(builder);


            
            builder.Entity<FoodItem>().HasData(
            new FoodItem { Id = 1, Name = "Raw Chicken Breast", Calories = 120, Protein = 22.5, Carbs = 0.0, Fats = 2.6 },
            new FoodItem { Id = 2, Name = "Cottage Cheese (Low Fat)", Calories = 84, Protein = 11.0, Carbs = 3.4, Fats = 2.3 },
            new FoodItem { Id = 3, Name = "Raw White Rice", Calories = 365, Protein = 7.1, Carbs = 80.0, Fats = 0.7 },
            new FoodItem { Id = 4, Name = "Raw Pasta", Calories = 371, Protein = 13.0, Carbs = 75.0, Fats = 1.5 },
            new FoodItem { Id = 5, Name = "Rolled Oats", Calories = 389, Protein = 16.9, Carbs = 66.3, Fats = 6.9 },
            new FoodItem { Id = 6, Name = "Whole Eggs (Raw)", Calories = 143, Protein = 12.6, Carbs = 0.7, Fats = 9.5 },
            new FoodItem { Id = 7, Name = "Canned Tuna (In Water)", Calories = 116, Protein = 25.5, Carbs = 0.0, Fats = 0.8 },
            new FoodItem { Id = 8, Name = "Whole Milk (3% Fat)", Calories = 61, Protein = 3.2, Carbs = 4.8, Fats = 3.3 },
            new FoodItem { Id = 9, Name = "Peanut Butter", Calories = 588, Protein = 25.0, Carbs = 20.0, Fats = 50.0 },
            new FoodItem { Id = 10, Name = "Greek Yogurt (Plain 0%)", Calories = 59, Protein = 10.0, Carbs = 3.6, Fats = 0.4 }
        );
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
