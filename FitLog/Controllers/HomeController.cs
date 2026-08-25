using FitLog.Models;
using FitLog.Models.ViewModels;

// ???? ?? ???? ????? ViewModels ?? ????????? ?? ???? ????? ?? ?? DashboardViewModel ?? ????? Models
// using FitLog.Models.ViewModels; 
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FitLog.Controllers
{
    public class HomeController : Controller
    {
        private readonly FoodContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(FoodContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View("Landing");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (user.Weight <= 0 || user.TargetCalories <= 0)
            {
                return RedirectToAction("Setup", "Profile");
            }

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            // ????? ??? ??? ???????
            var todaysMeals = await _context.DailyLogs
                .Include(d => d.FoodItem)
                .Where(d => d.UserId == user.Id && d.Date >= today && d.Date < tomorrow)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                UserName = user.UserName,
                Goal = user.Goal,
                Weight = user.Weight,
                TargetCalories = user.TargetCalories,
                TargetProtein = user.TargetProtein,
                TargetCarbs = user.TargetCarbs,
                TargetFats = user.TargetFats,
                ConsumedCalories = Math.Round(todaysMeals.Sum(m => m.TotalCalories), 0),
                ConsumedProtein = Math.Round(todaysMeals.Sum(m => m.TotalProtein), 1),
                ConsumedCarbs = Math.Round(todaysMeals.Sum(m => m.TotalCarbs), 1),
                ConsumedFats = Math.Round(todaysMeals.Sum(m => m.TotalFats), 1),
                TodaysMeals = todaysMeals
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}