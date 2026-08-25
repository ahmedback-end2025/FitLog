using Microsoft.AspNetCore.Identity;

namespace FitLog.Models
{
    public enum FitnessGoal { Bulking, Cutting }
    public class ApplicationUser:IdentityUser
    {
        public double Weight { get; set; }
        public double Height { get; set; }
        public FitnessGoal Goal { get; set; }

        public double TargetCalories { get; set; }
        public double TargetProtein { get; set; }
        public double TargetCarbs { get; set; }
        public double TargetFats { get; set; }


        public List<DailyLog> DailyLogs { get; set; }
    }
}
