using System;
using System.Collections.Generic;

namespace FitLog.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string UserName { get; set; }
        public FitnessGoal Goal { get; set; }
        public double Weight { get; set; }

       
        public double TargetCalories { get; set; }
        public double TargetProtein { get; set; }
        public double TargetCarbs { get; set; }
        public double TargetFats { get; set; }

        public double ConsumedCalories { get; set; }
        public double ConsumedProtein { get; set; }
        public double ConsumedCarbs { get; set; }
        public double ConsumedFats { get; set; }

        
        public int CaloriesPercent => TargetCalories > 0 ? (int)Math.Min((ConsumedCalories / TargetCalories) * 100, 100) : 0;
        public int ProteinPercent => TargetProtein > 0 ? (int)Math.Min((ConsumedProtein / TargetProtein) * 100, 100) : 0;
        public int CarbsPercent => TargetCarbs > 0 ? (int)Math.Min((ConsumedCarbs / TargetCarbs) * 100, 100) : 0;
        public int FatsPercent => TargetFats > 0 ? (int)Math.Min((ConsumedFats / TargetFats) * 100, 100) : 0;

        public List<DailyLog> TodaysMeals { get; set; } = new List<DailyLog>();
    }
}

